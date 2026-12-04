using Nipp.Core.Services.Settings;
using Nipp.Core.Services.Telephony;

namespace Nipp.Core.Tests.Services.Telephony;

/// <summary>
/// Wann der Netzteil der Einstellungen erneut an den Core geht (ADR-060).
///
/// <para>Gemessen am 04.12.2026: jedes Uebertragen riss den Transport ab
/// («Listening point destroying»), 21 von 21 Mal. Die <b>Gegenprobe ist die
/// wichtigere Haelfte</b> — eine zu grobe Bremse verschluckt den echten
/// Wechsel; deshalb jedes Feld einzeln.</para>
/// </summary>
public class NetworkApplyGateTests
{
    private const string Bundle = @"C:\x\roots.pem";

    private static NetworkApplyGate.Signature Sig(
        NetworkSettings? network = null, NatMediaSettings? nat = null, string? rootCa = Bundle) =>
        NetworkApplyGate.SignatureOf(network ?? new NetworkSettings(), nat ?? new NatMediaSettings(), rootCa);

    [Fact]
    public void Erster_Aufruf_wendet_alles_an()
    {
        Assert.Equal(NetworkApplyGate.Parts.All, NetworkApplyGate.Decide(null, Sig()));
    }

    [Fact]
    public void Gleicher_Stand_wendet_nichts_an()
    {
        Assert.Equal(NetworkApplyGate.Parts.None, NetworkApplyGate.Decide(Sig(), Sig()));
    }

    [Fact]
    public void Gleicher_Stand_aus_neuen_Objekten_wendet_nichts_an()
    {
        var a = Sig(new NetworkSettings { RtpPortMin = 1 }, new NatMediaSettings { StunServer = "stun.example" });
        var b = Sig(new NetworkSettings { RtpPortMin = 1 }, new NatMediaSettings { StunServer = "stun.example" });

        Assert.Equal(NetworkApplyGate.Parts.None, NetworkApplyGate.Decide(a, b));
    }

    [Fact]
    public void Nicht_uebertragene_Felder_loesen_nichts_aus()
    {
        var basis = Sig();
        var anders = Sig(
            new NetworkSettings { SipPort = 5099, DetectNetworkChanges = false, KeepAliveSeconds = 45 },
            new NatMediaSettings { TurnServer = "turn.example", TurnUsername = "x" });

        Assert.Equal(NetworkApplyGate.Parts.None, NetworkApplyGate.Decide(basis, anders));
    }

    public static TheoryData<string, NetworkSettings, NetworkApplyGate.Parts> NetzFelder => new()
    {
        { "RtpPortMin", new NetworkSettings { RtpPortMin = 8000 }, NetworkApplyGate.Parts.Network },
        { "RtpPortMax", new NetworkSettings { RtpPortMax = 8100 }, NetworkApplyGate.Parts.Network },
        { "SipDscp", new NetworkSettings { SipDscp = 0 }, NetworkApplyGate.Parts.Network },
        { "AudioDscp", new NetworkSettings { AudioDscp = 0 }, NetworkApplyGate.Parts.Network },
        { "Ipv6", new NetworkSettings { EnableIpv6 = true }, NetworkApplyGate.Parts.Network },
        { "KeepAlive aus", new NetworkSettings { KeepAliveSeconds = 0 }, NetworkApplyGate.Parts.Network },
        { "Zertifikatspruefung", new NetworkSettings { VerifyServerCertificate = false }, NetworkApplyGate.Parts.Certificates },
    };

    [Theory]
    [MemberData(nameof(NetzFelder))]
    public void Jedes_Netzfeld_wird_angewendet(string feld, NetworkSettings geaendert, NetworkApplyGate.Parts erwartet)
    {
        Assert.True(feld.Length > 0);
        Assert.Equal(erwartet, NetworkApplyGate.Decide(Sig(), Sig(geaendert)));
    }

    public static TheoryData<string, NatMediaSettings> NatFelder => new()
    {
        { "Stun", new NatMediaSettings { StunServer = "stun.example" } },
        { "Ice", new NatMediaSettings { EnableIce = false } },
        { "Turn", new NatMediaSettings { EnableTurn = true } },
        { "Verschluesselung", new NatMediaSettings { Encryption = MediaEncryptionSetting.Zrtp } },
        { "Erzwingen", new NatMediaSettings { EncryptionMandatory = true } },
        { "Adaptive Bitrate", new NatMediaSettings { AdaptiveBitrate = false } },
    };

    [Theory]
    [MemberData(nameof(NatFelder))]
    public void Jedes_NAT_Feld_wird_angewendet(string feld, NatMediaSettings geaendert)
    {
        Assert.True(feld.Length > 0);
        Assert.Equal(NetworkApplyGate.Parts.NatMedia, NetworkApplyGate.Decide(Sig(), Sig(nat: geaendert)));
    }

    [Fact]
    public void Anderes_Wurzelzertifikatsbuendel_wird_angewendet()
    {
        Assert.Equal(
            NetworkApplyGate.Parts.Certificates,
            NetworkApplyGate.Decide(Sig(), Sig(rootCa: @"C:\y\other.pem")));
    }

    [Fact]
    public void Buendel_das_erstmals_fehlt_oder_erscheint_wird_angewendet()
    {
        Assert.Equal(NetworkApplyGate.Parts.Certificates, NetworkApplyGate.Decide(Sig(rootCa: null), Sig()));
        Assert.Equal(NetworkApplyGate.Parts.Certificates, NetworkApplyGate.Decide(Sig(), Sig(rootCa: null)));
    }

    [Fact]
    public void Reine_Audio_und_Codec_Aenderung_beruehrt_den_Netzteil_nicht()
    {
        // Die Signatur kennt Audio und Codecs gar nicht: wer nur den
        // Echo-Schalter oder die Codec-Reihenfolge aendert, baut dieselbe
        // Signatur wie vorher.
        var vorher = new NippSettings();
        var nachher = new NippSettings
        {
            Audio = new AudioSettings { EchoCancellation = !vorher.Audio.EchoCancellation },
            Codecs = new CodecSettings { Order = ["PCMA", "PCMU"] },
        };

        Assert.Equal(
            NetworkApplyGate.Parts.None,
            NetworkApplyGate.Decide(
                NetworkApplyGate.SignatureOf(vorher.Network, vorher.NatMedia, Bundle),
                NetworkApplyGate.SignatureOf(nachher.Network, nachher.NatMedia, Bundle)));
    }

    [Fact]
    public void Mehrere_Aenderungen_ergeben_mehrere_Teile()
    {
        var parts = NetworkApplyGate.Decide(
            Sig(),
            Sig(new NetworkSettings { EnableIpv6 = true, VerifyServerCertificate = false },
                new NatMediaSettings { StunServer = "stun.example" }));

        Assert.Equal(NetworkApplyGate.Parts.All, parts);
    }

    [Fact]
    public void Beschreibung_nennt_Teile_ohne_Werte()
    {
        Assert.Equal("nichts", NetworkApplyGate.Describe(NetworkApplyGate.Parts.None));
        Assert.Equal("Netzwerk, Zertifikate, NAT und Medien", NetworkApplyGate.Describe(NetworkApplyGate.Parts.All));
        Assert.Equal("Zertifikate", NetworkApplyGate.Describe(NetworkApplyGate.Parts.Certificates));
    }
}

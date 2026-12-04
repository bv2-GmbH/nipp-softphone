using Nipp.Core.Services.Settings;

namespace Nipp.Core.Services.Telephony;

/// <summary>
/// Entscheidet, ob die netz- und transportnahen Einstellungen erneut an den
/// Core gehen muessen (ADR-060, ADR-074: die Entscheidung ist eine reine
/// Klasse, die Ausfuehrung bleibt im <see cref="SettingsApplier"/>).
///
/// <para><b>Der Befund.</b> Im Protokoll vom 04.12.2026 stand bei 21 von 21
/// Speichervorgaengen innerhalb einer Millisekunde nach dem Uebertragen
/// «Listening point destroying [2] channels», danach ging die Anmeldung auf
/// Progress und alle BLF-Dialoge wurden neu aufgebaut — auch wenn nur der
/// Echo-Schalter oder die Codec-Reihenfolge geaendert worden war.
/// <b>Welcher Setter den Abbau ausloest, ist nicht gemessen</b>; deshalb
/// werden alle Kandidaten gleich behandelt und nur bei einer Aenderung
/// gesetzt.</para>
///
/// <para><b>Was verglichen wird, ist eine Signatur, nicht das Modell.</b>
/// <see cref="NetworkSettings"/> und <see cref="NatMediaSettings"/> tragen
/// Felder, die der Applier gar nicht uebertraegt (Turn-Server, Benutzername,
/// Erkennung von Netzwechseln, SIP-Port) — ein Vergleich der Records haette
/// bei deren Aenderung unnoetig neu aufgebaut. Die Signatur fuehrt genau das,
/// was auf den Core geschrieben wird, und den Pfad des Wurzelzertifikate-
/// Buendels.</para>
/// </summary>
public static class NetworkApplyGate
{
    /// <summary>Welche Teile neu zu uebertragen sind.</summary>
    [Flags]
    public enum Parts
    {
        None = 0,
        Network = 1,
        Certificates = 2,
        NatMedia = 4,
        All = Network | Certificates | NatMedia,
    }

    /// <summary>
    /// Der Stand, wie er auf den Core geschrieben wird. Nur Werte mit
    /// Wertvergleich (Zahlen, Schalter, Zeichenketten, Enum) — keine Liste.
    /// </summary>
    public sealed record Signature(
        int RtpPortMin,
        int RtpPortMax,
        int SipDscp,
        int AudioDscp,
        bool Ipv6,
        bool KeepAlive,
        bool VerifyServerCertificate,
        string? RootCaPath,
        MediaEncryptionSetting Encryption,
        bool EncryptionMandatory,
        bool AdaptiveBitrate,
        string StunServer,
        bool Ice,
        bool Turn);

    public static Signature SignatureOf(NetworkSettings network, NatMediaSettings nat, string? rootCaPath) =>
        new(
            network.RtpPortMin,
            network.RtpPortMax,
            network.SipDscp,
            network.AudioDscp,
            network.EnableIpv6,
            network.KeepAliveSeconds > 0,
            network.VerifyServerCertificate,
            rootCaPath,
            nat.Encryption,
            nat.EncryptionMandatory,
            nat.AdaptiveBitrate,
            nat.StunServer ?? string.Empty,
            nat.EnableIce,
            nat.EnableTurn);

    /// <summary>
    /// <paramref name="previous"/> ist <c>null</c> beim ersten Aufruf (und
    /// nach einem neuen Core) — dann gilt alles.
    /// </summary>
    public static Parts Decide(Signature? previous, Signature current)
    {
        if (previous is null)
        {
            return Parts.All;
        }

        var parts = Parts.None;

        if (previous.RtpPortMin != current.RtpPortMin
            || previous.RtpPortMax != current.RtpPortMax
            || previous.SipDscp != current.SipDscp
            || previous.AudioDscp != current.AudioDscp
            || previous.Ipv6 != current.Ipv6
            || previous.KeepAlive != current.KeepAlive)
        {
            parts |= Parts.Network;
        }

        if (previous.VerifyServerCertificate != current.VerifyServerCertificate
            || !string.Equals(previous.RootCaPath, current.RootCaPath, StringComparison.Ordinal))
        {
            parts |= Parts.Certificates;
        }

        if (previous.Encryption != current.Encryption
            || previous.EncryptionMandatory != current.EncryptionMandatory
            || previous.AdaptiveBitrate != current.AdaptiveBitrate
            || !string.Equals(previous.StunServer, current.StunServer, StringComparison.Ordinal)
            || previous.Ice != current.Ice
            || previous.Turn != current.Turn)
        {
            parts |= Parts.NatMedia;
        }

        return parts;
    }

    /// <summary>Die Teile als Text fuers Protokoll — ohne Werte.</summary>
    public static string Describe(Parts parts)
    {
        if (parts == Parts.None)
        {
            return "nichts";
        }

        var names = new List<string>();

        if (parts.HasFlag(Parts.Network))
        {
            names.Add("Netzwerk");
        }

        if (parts.HasFlag(Parts.Certificates))
        {
            names.Add("Zertifikate");
        }

        if (parts.HasFlag(Parts.NatMedia))
        {
            names.Add("NAT und Medien");
        }

        return string.Join(", ", names);
    }
}

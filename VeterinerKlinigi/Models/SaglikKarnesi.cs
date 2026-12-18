namespace VeterinerKlinigi.Models;

public record SaglikKarnesi(
    EvcilHayvan Hayvan,
    List<AsiKaydi> Asilar,
    List<KarneMuayenesi> Muayeneler);

public record KarneMuayenesi(
    DateTime BaslangicUtc, string Hizmet, string Hekim, string? Not);

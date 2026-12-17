namespace Personas.Domain.Entities;

/// <summary>Documento de identidad de una persona (tabla persona_documento).</summary>
public sealed class PersonaDocumento
{
    /// <summary>Codigo de RUC en tipo_documento_identidad.</summary>
    public const string TipoRuc = "6";

    public int PersonaId { get; private set; }
    public string TipoDocumento { get; private set; } = default!;
    public string Numero { get; private set; } = default!;

    private PersonaDocumento() { }

    public static PersonaDocumento CrearRuc(int personaId, string numero)
        => new() { PersonaId = personaId, TipoDocumento = TipoRuc, Numero = numero };

    public void CambiarNumero(string numero) => Numero = numero;

    /// <summary>El RUC tiene exactamente 11 digitos.</summary>
    public static bool EsRucValido(string numero)
        => numero.Length == 11 && numero.All(c => c is >= '0' and <= '9');
}

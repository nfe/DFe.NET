namespace NFe.Classes.Informacoes
{
    /// <summary>
    ///     C23/E21 - Grupo de identificação adicional do emitente ou do destinatário (NT 2025.002-RTC v1.60,
    ///     TIdentificacaoAdicional). Choice: informe só um dos dois.
    /// </summary>
    public class gIdentificacaoAdicional
    {
        /// <summary>
        ///     C24/E22 - CPF adicional
        /// </summary>
        public string CPFAdicional { get; set; }

        /// <summary>
        ///     C25/E23 - CNPJ adicional
        /// </summary>
        public string CNPJAdicional { get; set; }

        public bool ShouldSerializeCPFAdicional() => !string.IsNullOrEmpty(CPFAdicional);

        public bool ShouldSerializeCNPJAdicional() => !string.IsNullOrEmpty(CNPJAdicional);
    }
}

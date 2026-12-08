namespace NFe.Classes.Informacoes.Emitente
{
    /// <summary>
    ///     C26 - Grupo de informações de Contranota de Produtor Rural (NT 2025.002-RTC v1.60)
    /// </summary>
    public class gContranotaPR
    {
        /// <summary>
        ///     C27 - Código do tipo de operação da contranota de produtor rural (TcIndOpCN):
        ///     <para>1 - Contranota de fixação</para>
        ///     <para>2 - Contranota simples</para>
        ///     <para>3 - NF-e de Entrada de complementação</para>
        ///     <para>4 - NF-e de Entrada, sem emissão de nota pelo produtor rural</para>
        ///     <para>5 - NF-e de Entrada, com emissão de nota posterior pelo produtor rural</para>
        /// </summary>
        public int cIndOpCN { get; set; }
    }
}

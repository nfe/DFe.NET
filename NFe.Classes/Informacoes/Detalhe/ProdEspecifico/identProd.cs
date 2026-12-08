namespace NFe.Classes.Informacoes.Detalhe.ProdEspecifico
{
    /// <summary>
    ///     LC01 - Identificação do produto (NT 2025.002-RTC v1.60). Faz parte da choice de produto específico
    ///     (veicProd, med, arma, comb, nRECOPI, identProd).
    /// </summary>
    public class identProd : ProdutoEspecifico
    {
        /// <summary>
        ///     LC02 - Tipo de identificação: 01 RENAVAM, 02 TIE/PRPM, 03 RAB, 04 IMEI, 05 número de série,
        ///     90 rastreamento do fabricante ou órgão, 91 outra forma, 99 conforme a NT.
        /// </summary>
        public string tpIdentProd { get; set; }

        /// <summary>
        ///     LC03 - Código de identificação do produto (2 a 50 caracteres)
        /// </summary>
        public string cIdentProd { get; set; }

        /// <summary>
        ///     LC04 - Identificador de veículo automotor: 0 não é; 1 é veículo automotor
        /// </summary>
        public int? indAutomotor { get; set; }

        public bool ShouldSerializetpIdentProd() => !string.IsNullOrEmpty(tpIdentProd);

        public bool ShouldSerializecIdentProd() => !string.IsNullOrEmpty(cIdentProd);

        public bool ShouldSerializeindAutomotor() => indAutomotor.HasValue;
    }
}

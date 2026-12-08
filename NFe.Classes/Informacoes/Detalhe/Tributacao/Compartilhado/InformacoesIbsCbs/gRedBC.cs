using DFe.Utils;

namespace NFe.Classes.Informacoes.Detalhe.Tributacao.Compartilhado.InformacoesIbsCbs
{
    /// <summary>
    ///     UB16a - Grupo de redução da base de cálculo (arts. 406 e 407 da LC 214/25, NT 2025.002-RTC v1.60).
    ///     Permitido com indBemMovelUsado 2 ou 3.
    /// </summary>
    public class gRedBC
    {
        private decimal? _vRedBCIBS;
        private decimal? _vRedBCCBS;

        /// <summary>
        ///     UB16b - Valor da redução da base de cálculo do IBS
        /// </summary>
        public decimal? vRedBCIBS
        {
            get => _vRedBCIBS.Arredondar(2);
            set => _vRedBCIBS = value;
        }

        /// <summary>
        ///     UB16c - Valor da redução da base de cálculo da CBS
        /// </summary>
        public decimal? vRedBCCBS
        {
            get => _vRedBCCBS.Arredondar(2);
            set => _vRedBCCBS = value;
        }

        public bool ShouldSerializevRedBCIBS() => vRedBCIBS.HasValue;

        public bool ShouldSerializevRedBCCBS() => vRedBCCBS.HasValue;
    }
}

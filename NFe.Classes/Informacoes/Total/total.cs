/********************************************************************************/
/* Projeto: Biblioteca ZeusNFe                                                  */
/* Biblioteca C# para emissão de Nota Fiscal Eletrônica - NFe e Nota Fiscal de  */
/* Consumidor Eletrônica - NFC-e (http://www.nfe.fazenda.gov.br)                */
/*                                                                              */
/* Direitos Autorais Reservados (c) 2014 Adenilton Batista da Silva             */
/*                                       Zeusdev Tecnologia LTDA ME             */
/*                                                                              */
/*  Você pode obter a última versão desse arquivo no GitHub                     */
/* localizado em https://github.com/adeniltonbs/Zeus.Net.NFe.NFCe               */
/*                                                                              */
/*                                                                              */
/*  Esta biblioteca é software livre; você pode redistribuí-la e/ou modificá-la */
/* sob os termos da Licença Pública Geral Menor do GNU conforme publicada pela  */
/* Free Software Foundation; tanto a versão 2.1 da Licença, ou (a seu critério) */
/* qualquer versão posterior.                                                   */
/*                                                                              */
/*  Esta biblioteca é distribuída na expectativa de que seja útil, porém, SEM   */
/* NENHUMA GARANTIA; nem mesmo a garantia implícita de COMERCIABILIDADE OU      */
/* ADEQUAÇÃO A UMA FINALIDADE ESPECÍFICA. Consulte a Licença Pública Geral Menor*/
/* do GNU para mais detalhes. (Arquivo LICENÇA.TXT ou LICENSE.TXT)              */
/*                                                                              */
/*  Você deve ter recebido uma cópia da Licença Pública Geral Menor do GNU junto*/
/* com esta biblioteca; se não, escreva para a Free Software Foundation, Inc.,  */
/* no endereço 59 Temple Street, Suite 330, Boston, MA 02111-1307 USA.          */
/* Você também pode obter uma copia da licença em:                              */
/* http://www.opensource.org/licenses/lgpl-license.php                          */
/*                                                                              */
/* Zeusdev Tecnologia LTDA ME - adenilton@zeusautomacao.com.br                  */
/* http://www.zeusautomacao.com.br/                                             */
/* Rua Comendador Francisco josé da Cunha, 111 - Itabaiana - SE - 49500-000     */
/********************************************************************************/

using NFe.Classes.Informacoes.Total.IbsCbs;

namespace NFe.Classes.Informacoes.Total
{
    public class total
    {
        private decimal? _vNFTot;
        private decimal? _vProdLiqTot;
        private decimal? _vProdFinalTot;
        private decimal? _vDescLiqTot;
        private decimal? _vDescFinalTot;
        private decimal? _vFreteLiqTot;
        private decimal? _vFreteFinalTot;
        private decimal? _vSegLiqTot;
        private decimal? _vSegFinalTot;
        private decimal? _vOutroLiqTot;
        private decimal? _vOutroFinalTot;

        /// <summary>
        ///     W01a - Valor Total Líquido dos Produtos ou Serviços, sem tributos (NT 2026.008):
        ///     soma dos vProdLiq dos itens.
        /// </summary>
        public decimal? vProdLiqTot
        {
            get => _vProdLiqTot;
            set => _vProdLiqTot = value.Arredondar(2);
        }

        public bool ShouldSerializevProdLiqTot() => vProdLiqTot.HasValue;

        /// <summary>
        ///     W01b - Valor Total Final dos Produtos ou Serviços (NT 2026.012): soma dos vProdFinal dos itens.
        /// </summary>
        public decimal? vProdFinalTot
        {
            get => _vProdFinalTot;
            set => _vProdFinalTot = value.Arredondar(2);
        }

        public bool ShouldSerializevProdFinalTot() => vProdFinalTot.HasValue;

        /// <summary>
        ///     W01c - Valor Total Líquido do Desconto (NT 2026.012): soma dos vDescLiq dos itens.
        /// </summary>
        public decimal? vDescLiqTot
        {
            get => _vDescLiqTot;
            set => _vDescLiqTot = value.Arredondar(2);
        }

        public bool ShouldSerializevDescLiqTot() => vDescLiqTot.HasValue;

        /// <summary>
        ///     W01d - Valor Total Final do Desconto (NT 2026.012): soma dos vDescFinal dos itens.
        /// </summary>
        public decimal? vDescFinalTot
        {
            get => _vDescFinalTot;
            set => _vDescFinalTot = value.Arredondar(2);
        }

        public bool ShouldSerializevDescFinalTot() => vDescFinalTot.HasValue;

        /// <summary>
        ///     W01e - Valor Total Líquido do Frete (NT 2026.012): soma dos vFreteLiq dos itens.
        /// </summary>
        public decimal? vFreteLiqTot
        {
            get => _vFreteLiqTot;
            set => _vFreteLiqTot = value.Arredondar(2);
        }

        public bool ShouldSerializevFreteLiqTot() => vFreteLiqTot.HasValue;

        /// <summary>
        ///     W01f - Valor Total Final do Frete (NT 2026.012): soma dos vFreteFinal dos itens.
        /// </summary>
        public decimal? vFreteFinalTot
        {
            get => _vFreteFinalTot;
            set => _vFreteFinalTot = value.Arredondar(2);
        }

        public bool ShouldSerializevFreteFinalTot() => vFreteFinalTot.HasValue;

        /// <summary>
        ///     W01g - Valor Total Líquido do Seguro (NT 2026.012): soma dos vSegLiq dos itens.
        /// </summary>
        public decimal? vSegLiqTot
        {
            get => _vSegLiqTot;
            set => _vSegLiqTot = value.Arredondar(2);
        }

        public bool ShouldSerializevSegLiqTot() => vSegLiqTot.HasValue;

        /// <summary>
        ///     W01h - Valor Total Final do Seguro (NT 2026.012): soma dos vSegFinal dos itens.
        /// </summary>
        public decimal? vSegFinalTot
        {
            get => _vSegFinalTot;
            set => _vSegFinalTot = value.Arredondar(2);
        }

        public bool ShouldSerializevSegFinalTot() => vSegFinalTot.HasValue;

        /// <summary>
        ///     W01i - Valor Total Líquido das Outras Despesas Acessórias (NT 2026.012): soma dos vOutroLiq dos itens.
        /// </summary>
        public decimal? vOutroLiqTot
        {
            get => _vOutroLiqTot;
            set => _vOutroLiqTot = value.Arredondar(2);
        }

        public bool ShouldSerializevOutroLiqTot() => vOutroLiqTot.HasValue;

        /// <summary>
        ///     W01j - Valor Total Final das Outras Despesas Acessórias (NT 2026.012): soma dos vOutroFinal dos itens.
        /// </summary>
        public decimal? vOutroFinalTot
        {
            get => _vOutroFinalTot;
            set => _vOutroFinalTot = value.Arredondar(2);
        }

        public bool ShouldSerializevOutroFinalTot() => vOutroFinalTot.HasValue;

        /// <summary>
        ///     W02 - Grupo Totais referentes ao ICMS
        /// </summary>
        public ICMSTot ICMSTot { get; set; }

        /// <summary>
        ///     W17 - Grupo Totais referentes ao ISSQN
        /// </summary>
        public ISSQNtot ISSQNtot { get; set; }

        /// <summary>
        ///     W23 - Grupo Retenções de Tributos
        /// </summary>
        public retTrib retTrib { get; set; }

        /// <summary>
        ///     W31 - Grupo total do imposto seletivo
        /// </summary>
        public ISTot ISTot { get; set; }

        /// <summary>
        ///     W34 - Totais da NF-e com IBS e CBS
        /// </summary>
        public IBSCBSTot IBSCBSTot { get; set; }

        /// <summary>
        ///     W60 - Valor total da NF-e com IBS / CBS / IS
        /// </summary>
        public decimal? vNFTot
        {
            get => _vNFTot;
            set => _vNFTot = value.Arredondar(2);
        }
        
        public bool ShouldSerializevNFTot() => vNFTot.HasValue;
    }
}
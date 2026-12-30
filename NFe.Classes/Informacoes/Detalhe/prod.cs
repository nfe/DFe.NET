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

using System.Collections.Generic;
using System.Xml.Serialization;
using NFe.Classes.Informacoes.Detalhe.DeclaracaoImportacao;
using NFe.Classes.Informacoes.Detalhe.Exportacao;
using NFe.Classes.Informacoes.Detalhe.ProdEspecifico;

namespace NFe.Classes.Informacoes.Detalhe
{
    public class prod
    {
        public prod()
        {
            NVE = new List<string>();
        }

        private string _nRecopi;
        private List<ProdutoEspecifico> _produtoEspecifico;
        private decimal _qcom;
        private decimal _qtrib;
        private decimal _vprod;
        private decimal _vUnTrib;
        private decimal? _vFrete;
        private decimal? _vSeg;
        private decimal? _vDesc;
        private decimal? _vOutro;
        private string _cEan;
        private string _cEanTrib;
        private decimal _vUnCom;
        private decimal? _vUnComLiq;
        private decimal? _vProdLiq;
        private decimal? _vUnComFinal;
        private decimal? _vProdFinal;
        private decimal? _vFreteLiq;
        private decimal? _vFreteFinal;
        private decimal? _vSegLiq;
        private decimal? _vSegFinal;
        private decimal? _vDescLiq;
        private decimal? _vDescFinal;
        private decimal? _vOutroLiq;
        private decimal? _vOutroFinal;

        /// <summary>
        ///     I02 - Código do produto ou serviço
        /// </summary>
        public string cProd { get; set; }

        /// <summary>
        ///     I03 - GTIN (Global Trade Item Number) do produto, antigo código EAN ou código de barras
        /// </summary>
        public string cEAN
        {
            get { return _cEan ?? string.Empty; } //Sempre serializar o campo cEAN, mesmo que não tenha valor 
            set { _cEan = value ?? string.Empty; }
        }

        /// <summary>
        ///     I03a - Código de barras diferente do padrão GTIN
        /// </summary>
        public string cBarra { get; set; }

        /// <summary>
        ///     I04 - Descrição do produto ou serviço
        /// </summary>
        public string xProd { get; set; }

        /// <summary>
        ///     I05 - Código NCM (8 posições). Em caso de item de serviço ou item que não tenham produto (Ex. transferência de
        ///     crédito, crédito do ativo imobilizado, etc.), informar o código 00 (zeros) (v2.0)
        /// </summary>
        public string NCM { get; set; }

        /// <summary>
        ///     105a - Nomenclatura de Valor aduaneio e Estatístico
        ///     <para>Ocorrência: 0-8</para>
        /// </summary>
        [XmlElement("NVE")]
        public List<string> NVE { get; set; }

        /// <summary>
        /// I05c - Código CEST
        /// </summary>
        public string CEST { get; set; }

        /// <summary>
        /// Versão 4.00
        /// Indicador de Produção em escala relevante, conforme Cláusula 23 do Convenio ICMS 52/2017 ||||
        /// Nota: preenchimento obrigatório para produtos com NCM
        /// relacionado no Anexo XXVII do Convenio 52/2017
        /// </summary>
        public indEscala? indEscala { get; set; }

        public bool indEscalaSpecified
        {
            get { return indEscala.HasValue; }
        }

        /// <summary>
        /// Versão 4.00
        /// CNPJ do Fabricante da Mercadoria, obrigatório para produto em escala NÃO relevante.
        /// </summary>
        public string CNPJFab { get; set; }

        /// <summary>
        /// Versão 4.00
        /// I05f Código de Benefício fiscal utilizado pela UF, aplicado ao item. Obs: Deve ser utilizado o mesmo código adotado na EFD e outras
        /// declarações, nas UF que o exigem.
        /// </summary>
        public string cBenef { get; set; }

        /// <summary>
        /// I05G - Grupo de Informações sobre o Crédito Presumido
        /// Versão 4.00 - NT 2019.001
        /// </summary>
        [XmlElement("gCred")]
        public List<gCred> gCred { get; set; }
        
        /// <summary>
        /// I05K - Classificação para subapuração do IBS na ZFM
        /// </summary>
        public  tpCredPresIBSZFM? tpCredPresIBSZFM { get; set; }

        /// <summary>
        ///     I06 - Código EX TIPI (3 posições)
        /// </summary>
        public string EXTIPI { get; set; }

        /// <summary>
        ///     I07 - Número do DPI - Demonstrativo de Produto Internado (NT 2025.002-RTC v1.60)
        /// </summary>
        public string nDPI { get; set; }

        /// <summary>
        ///     I08 - Código Fiscal de Operações e Prestações
        /// </summary>
        public int CFOP { get; set; }

        /// <summary>
        ///     I09 - Unidade comercial
        /// </summary>
        public string uCom { get; set; }

        /// <summary>
        ///     I10 - Quantidade Comercial  do produto, alterado para aceitar de 0 a 4 casas decimais e 11 inteiros.
        /// </summary>
        public decimal qCom
        {
            get { return _qcom; }
            set { _qcom = value.Arredondar(4); }
        }

        /// <summary>
        ///     I10a - Valor Unitário de Comercialização
        /// </summary>
        public decimal vUnCom
        {
            get { return _vUnCom; }
            set { _vUnCom = value.Arredondar(10); }
        }

        /// <summary>
        ///     I11 - Valor Total Bruto dos Produtos ou Serviços
        /// </summary>
        public decimal vProd
        {
            get { return _vprod; }
            set { _vprod = value.Arredondar(2); }
        }

        /// <summary>
        ///     I11b - Valor Líquido Unitário do Produto ou Serviço, sem tributos (NT 2026.008).
        ///     <para>Sequência I11a, opcional: sai junto com <see cref="vProdLiq" />.</para>
        /// </summary>
        public decimal? vUnComLiq
        {
            get { return _vUnComLiq; }
            set { _vUnComLiq = value.Arredondar(10); }
        }

        /// <summary>
        ///     I11c - Valor Líquido do Produto ou Serviço, sem tributos (NT 2026.008)
        /// </summary>
        public decimal? vProdLiq
        {
            get { return _vProdLiq; }
            set { _vProdLiq = value.Arredondar(2); }
        }

        /// <summary>
        ///     I11e - Valor Unitário Final do Produto ou Serviço, com o IBS, a CBS e o IS da operação (NT 2026.012).
        ///     <para>Sequência I11d, opcional: sai junto com <see cref="vProdFinal" />.</para>
        /// </summary>
        public decimal? vUnComFinal
        {
            get { return _vUnComFinal; }
            set { _vUnComFinal = value.Arredondar(10); }
        }

        /// <summary>
        ///     I11f - Valor Final do Produto ou Serviço, com o IBS, a CBS e o IS da operação (NT 2026.012)
        /// </summary>
        public decimal? vProdFinal
        {
            get { return _vProdFinal; }
            set { _vProdFinal = value.Arredondar(2); }
        }

        /// <summary>
        ///     I12 - GTIN (Global Trade Item Number) do produto, antigo código EAN ou código de barras
        /// </summary>
        public string cEANTrib
        {
            get { return _cEanTrib ?? string.Empty; } //Sempre serializar o campo cEANTrib, mesmo que não tenha valor 
            set { _cEanTrib = value ?? string.Empty; }
        }

        /// <summary>
        ///     I12a - Código de Barras da unidade tributável que seja diferente do padrão GTIN
        /// </summary>
        public string cBarraTrib { get; set; }

        /// <summary>
        ///     I13 - Unidade Tributável
        /// </summary>
        public string uTrib { get; set; }

        /// <summary>
        ///     I14 - Quantidade Tributável
        /// </summary>
        public decimal qTrib
        {
            get { return _qtrib; }
            set { _qtrib = value.Arredondar(4); }
        }

        /// <summary>
        ///     I14a - Valor Unitário de tributação
        /// </summary>
        public decimal vUnTrib
        {
            get { return _vUnTrib; }
            set { _vUnTrib = value.Arredondar(10); }
        }

        /// <summary>
        ///     I15 - Valor Total do Frete
        /// </summary>
        public decimal? vFrete
        {
            get { return _vFrete.Arredondar(2); }
            set { _vFrete = value.Arredondar(2); }
        }

        /// <summary>
        ///     I15b - Valor Líquido do Frete, sem tributos (NT 2026.012).
        ///     <para>Sequência I15a, opcional: sai junto com <see cref="vFreteFinal" />.</para>
        /// </summary>
        public decimal? vFreteLiq
        {
            get { return _vFreteLiq; }
            set { _vFreteLiq = value.Arredondar(2); }
        }

        /// <summary>
        ///     I15c - Valor Final do Frete, com o IBS, a CBS e o IS da operação (NT 2026.012)
        /// </summary>
        public decimal? vFreteFinal
        {
            get { return _vFreteFinal; }
            set { _vFreteFinal = value.Arredondar(2); }
        }

        /// <summary>
        ///     I16 - Valor Total do Seguro
        /// </summary>
        public decimal? vSeg
        {
            get { return _vSeg.Arredondar(2); }
            set { _vSeg = value.Arredondar(2); }
        }

        /// <summary>
        ///     I16b - Valor Líquido do Seguro, sem tributos (NT 2026.012).
        ///     <para>Sequência I16a, opcional: sai junto com <see cref="vSegFinal" />.</para>
        /// </summary>
        public decimal? vSegLiq
        {
            get { return _vSegLiq; }
            set { _vSegLiq = value.Arredondar(2); }
        }

        /// <summary>
        ///     I16c - Valor Final do Seguro, com o IBS, a CBS e o IS da operação (NT 2026.012)
        /// </summary>
        public decimal? vSegFinal
        {
            get { return _vSegFinal; }
            set { _vSegFinal = value.Arredondar(2); }
        }

        /// <summary>
        ///     I17 - Valor do Desconto
        /// </summary>
        public decimal? vDesc
        {
            get { return _vDesc.Arredondar(2); }
            set { _vDesc = value.Arredondar(2); }
        }

        /// <summary>
        ///     I17.2 - Valor Líquido do Desconto, sem tributos (NT 2026.012).
        ///     <para>Sequência I17.1, opcional: sai junto com <see cref="vDescFinal" />.</para>
        /// </summary>
        public decimal? vDescLiq
        {
            get { return _vDescLiq; }
            set { _vDescLiq = value.Arredondar(2); }
        }

        /// <summary>
        ///     I17.3 - Valor Final do Desconto, com o IBS, a CBS e o IS da operação (NT 2026.012)
        /// </summary>
        public decimal? vDescFinal
        {
            get { return _vDescFinal; }
            set { _vDescFinal = value.Arredondar(2); }
        }

        /// <summary>
        ///     I17a - Outras despesas acessórias
        /// </summary>
        public decimal? vOutro
        {
            get { return _vOutro.Arredondar(2); }
            set { _vOutro = value.Arredondar(2); }
        }

        /// <summary>
        ///     I17g - Valor Líquido das Outras Despesas Acessórias, sem tributos (NT 2026.012).
        ///     <para>Sequência I17f, opcional: sai junto com <see cref="vOutroFinal" />.</para>
        /// </summary>
        public decimal? vOutroLiq
        {
            get { return _vOutroLiq; }
            set { _vOutroLiq = value.Arredondar(2); }
        }

        /// <summary>
        ///     I17h - Valor Final das Outras Despesas Acessórias, com o IBS, a CBS e o IS da operação (NT 2026.012)
        /// </summary>
        public decimal? vOutroFinal
        {
            get { return _vOutroFinal; }
            set { _vOutroFinal = value.Arredondar(2); }
        }

        /// <summary>
        ///     I17b - Indica se valor do Item (vProd) entra no valor total da NF-e (vProd)
        /// </summary>
        public IndicadorTotal indTot { get; set; }

        /// <summary>
        ///     I17c - Indicador de fornecimento de bem móvel usado
        /// </summary>
        public IndBemMovelUsado? indBemMovelUsado { get; set; }

        /// <summary>
        ///     I17d - Código de atividade do Simples Nacional para cálculo do IBS/CBS (NT 2026.005)
        ///     <para>Opcional (0-1): só quando o emitente é optante do Simples Nacional ou está com opção pendente.</para>
        /// </summary>
        public CodigoAtividadeSimplesNacional? cAtivSN { get; set; }
        
        /// <summary>
        ///     I18 - Declaração de Importação
        /// </summary>
        [XmlElement("DI")]
        public List<DI> DI { get; set; }

        /// <summary>
        ///     I50 - Grupo de informações de exportação para o item
        /// </summary>
        [XmlElement("detExport")]
        public List<detExport> detExport { get; set; }

        /// <summary>
        ///     I60 - Número do Pedido de Compra
        /// </summary>
        public string xPed { get; set; }

        /// <summary>
        ///     I61 - Item do Pedido de Compra
        /// </summary>
        public int? nItemPed { get; set; }

        /// <summary>
        ///     I70 - Número de controle da FCI - Ficha de Conteúdo de Importação
        /// </summary>
        public string nFCI { get; set; }

        /// <summary>
        /// I80 - Detalhamento de produto sujeito a rastreabilidade
        /// Versão 4.00
        /// </summary>
        [XmlElement("rastro")]
        public List<rastro> rastro { get; set; }

        /// <summary>
        ///     <para>129 (veicProd) - Detalhamento de Veículos novos</para>
        ///     <para>K01 (med) - Detalhamento de Medicamentos e de matérias-primas farmacêuticas</para>
        ///     <para>L01 (arma) - Detalhamento de Armamento</para>
        ///     <para>LA01 (comb) - Informações específicas para combustíveis líquidos e lubrificantes</para>
        /// </summary>
        [XmlElement("veicProd", typeof(veicProd))]
        [XmlElement("med", typeof(med))]
        [XmlElement("arma", typeof(arma))]
        [XmlElement("comb", typeof(comb))]
        [XmlElement("identProd", typeof(identProd))]
        public List<ProdutoEspecifico> ProdutoEspecifico
        {
            get { return _produtoEspecifico; }
            set
            {
                nRECOPI = null; //ProdutoEspecifico e nRECOPI são mutuamente exclusivos
                _produtoEspecifico = value;
            }
        }

        /// <summary>
        ///     LB01 - Número do RECOPI
        /// </summary>
        public string nRECOPI
        {
            get { return _nRecopi; }
            set
            {
                if (string.IsNullOrEmpty(value)) return;
                ProdutoEspecifico = null; //ProdutoEspecifico e nRECOPI são mutuamente exclusivos
                _nRecopi = value;
            }
        }

        public bool ShouldSerializenItemPed()
        {
            return nItemPed.HasValue;
        }

        // I11a é uma sequência (vUnComLiq + vProdLiq): os dois saem juntos ou nenhum.
        public bool ShouldSerializevUnComLiq()
        {
            return vUnComLiq.HasValue && vProdLiq.HasValue;
        }

        public bool ShouldSerializevProdLiq()
        {
            return vUnComLiq.HasValue && vProdLiq.HasValue;
        }

        // NT 2026.012: cada par é uma sequência opcional do leiaute, com os dois campos obrigatórios dentro dela.
        // O par do frete, do seguro, do desconto e das outras despesas só sai com o campo original (I15b-10 e irmãs).
        private bool HasFinalValue => vUnComFinal.HasValue && vProdFinal.HasValue;
        private bool HasFreightPair => ShouldSerializevFrete() && vFreteLiq.HasValue && vFreteFinal.HasValue;
        private bool HasInsurancePair => ShouldSerializevSeg() && vSegLiq.HasValue && vSegFinal.HasValue;
        private bool HasDiscountPair => ShouldSerializevDesc() && vDescLiq.HasValue && vDescFinal.HasValue;
        private bool HasOthersPair => ShouldSerializevOutro() && vOutroLiq.HasValue && vOutroFinal.HasValue;

        public bool ShouldSerializevUnComFinal() => HasFinalValue;
        public bool ShouldSerializevProdFinal() => HasFinalValue;
        public bool ShouldSerializevFreteLiq() => HasFreightPair;
        public bool ShouldSerializevFreteFinal() => HasFreightPair;
        public bool ShouldSerializevSegLiq() => HasInsurancePair;
        public bool ShouldSerializevSegFinal() => HasInsurancePair;
        public bool ShouldSerializevDescLiq() => HasDiscountPair;
        public bool ShouldSerializevDescFinal() => HasDiscountPair;
        public bool ShouldSerializevOutroLiq() => HasOthersPair;
        public bool ShouldSerializevOutroFinal() => HasOthersPair;

        public bool ShouldSerializevFrete()
        {
            return vFrete.HasValue && vFrete > 0;
        }

        public bool ShouldSerializevSeg()
        {
            return vSeg.HasValue && vSeg > 0;
        }

        public bool ShouldSerializevDesc()
        {
            return vDesc.HasValue && vDesc > 0;
        }

        public bool ShouldSerializevOutro()
        {
            return vOutro.HasValue && vOutro > 0;
        }
        
        public bool ShouldSerializeindBemMovelUsado() => indBemMovelUsado.HasValue;

        public bool ShouldSerializenDPI() => !string.IsNullOrEmpty(nDPI);

        public bool ShouldSerializecAtivSN() => cAtivSN.HasValue;
        
        public bool ShouldSerializetpCredPresIBSZFM() => tpCredPresIBSZFM.HasValue;
    }
}

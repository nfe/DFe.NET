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

using System.Xml.Serialization;

namespace NFe.Classes.Servicos.Evento.Informacoes.TributoNaoInternalizado
{
    /// <summary>
    ///     P24 - Tributação regular do item, informada só para retificar a NF-e (evento 112124, NT 2026.011)
    /// </summary>
    public class gTribRegular
    {
        private decimal _pAliqEfetRegIBSUF;
        private decimal _vTribRegIBSUF;
        private decimal _pAliqEfetRegIBSMun;
        private decimal _vTribRegIBSMun;
        private decimal _pAliqEfetRegCBS;
        private decimal _vTribRegCBS;

        /// <summary>
        ///     P25 - Atributo "nItem" do elemento "det" do documento referenciado
        /// </summary>
        [XmlAttribute]
        public int nItem { get; set; }

        /// <summary>
        ///     P26 - Código de Situação Tributária do IBS e CBS
        /// </summary>
        [XmlElement(Order = 1)]
        public string CSTReg { get; set; }

        /// <summary>
        ///     P27 - Código de Classificação Tributária do IBS e CBS
        /// </summary>
        [XmlElement(Order = 2)]
        public string cClassTribReg { get; set; }

        /// <summary>
        ///     P28 - Alíquota do IBS da UF (percentual)
        /// </summary>
        [XmlElement(Order = 3)]
        public decimal pAliqEfetRegIBSUF
        {
            get => _pAliqEfetRegIBSUF;
            set => _pAliqEfetRegIBSUF = value.Arredondar(4);
        }

        /// <summary>
        ///     P29 - Valor do IBS da UF
        /// </summary>
        [XmlElement(Order = 4)]
        public decimal vTribRegIBSUF
        {
            get => _vTribRegIBSUF;
            set => _vTribRegIBSUF = value.Arredondar(2);
        }

        /// <summary>
        ///     P30 - Alíquota do IBS do Município (percentual)
        /// </summary>
        [XmlElement(Order = 5)]
        public decimal pAliqEfetRegIBSMun
        {
            get => _pAliqEfetRegIBSMun;
            set => _pAliqEfetRegIBSMun = value.Arredondar(4);
        }

        /// <summary>
        ///     P31 - Valor do IBS do Município
        /// </summary>
        [XmlElement(Order = 6)]
        public decimal vTribRegIBSMun
        {
            get => _vTribRegIBSMun;
            set => _vTribRegIBSMun = value.Arredondar(2);
        }

        /// <summary>
        ///     P32 - Alíquota da CBS (percentual)
        /// </summary>
        [XmlElement(Order = 7)]
        public decimal pAliqEfetRegCBS
        {
            get => _pAliqEfetRegCBS;
            set => _pAliqEfetRegCBS = value.Arredondar(4);
        }

        /// <summary>
        ///     P33 - Valor da CBS
        /// </summary>
        [XmlElement(Order = 8)]
        public decimal vTribRegCBS
        {
            get => _vTribRegCBS;
            set => _vTribRegCBS = value.Arredondar(2);
        }
    }
}

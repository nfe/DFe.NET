using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFe.Classes.Informacoes.Detalhe.Tributacao.Estadual;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace NFCe.Testes
{
    /// <summary>
    ///     Grupo NB01 (ICMS Previsto no Pagamento Antecipado, NT 2026.008).
    ///     <para>
    ///         O grupo é obrigatório na Nota de Débito 06 e no tpOperGov = 4 a partir de 01/02/2027 em
    ///         homologação e 01/03/2027 em produção (NB01-30, rejeição 1281). Estes testes travam o que a
    ///         regra exige: o grupo sai com o nome e a posição certos, e o valor 0 é emitido, nunca omitido.
    ///     </para>
    /// </summary>
    [TestClass]
    public class ICMSPrevistoPagtoAntecipTests
    {
        private static string Serializar(decimal valor)
        {
            var icms = new ICMS { TipoICMS = new ICMSPrevistoPagtoAntecip { vICMSPrevisto = valor } };
            var serializer = new XmlSerializer(typeof(ICMS));
            var namespaces = new XmlSerializerNamespaces();
            namespaces.Add(string.Empty, string.Empty);

            using (var writer = new StringWriter())
            {
                serializer.Serialize(writer, icms, namespaces);
                return writer.ToString();
            }
        }

        [TestMethod]
        public void Valor_informado_sai_dentro_do_grupo()
        {
            var xml = Serializar(1234.56m);

            StringAssert.Contains(xml, "<ICMSPrevistoPagtoAntecip>");
            StringAssert.Contains(xml, "<vICMSPrevisto>1234.56</vICMSPrevisto>");
        }

        /// <summary>
        ///     NB02, Observação 1: em cenários onde não haverá ICMS devido no fornecimento, informar 0.
        ///     Tornar o campo omissível (decimal? ou ShouldSerialize) faria o 0 sumir do XML e produziria
        ///     a própria rejeição 1281 que o grupo existe para evitar.
        /// </summary>
        [TestMethod]
        public void Valor_zero_e_emitido_e_nao_omitido()
        {
            var xml = Serializar(0m);

            StringAssert.Contains(xml, "<vICMSPrevisto>0.00</vICMSPrevisto>");
        }

        [TestMethod]
        public void Desserializacao_devolve_o_mesmo_tipo_e_valor()
        {
            var xml = Serializar(98.70m);
            var serializer = new XmlSerializer(typeof(ICMS));

            using (var reader = new StringReader(xml))
            {
                var icms = (ICMS)serializer.Deserialize(reader);

                Assert.IsInstanceOfType(icms.TipoICMS, typeof(ICMSPrevistoPagtoAntecip));
                Assert.AreEqual(98.70m, ((ICMSPrevistoPagtoAntecip)icms.TipoICMS).vICMSPrevisto);
            }
        }

        /// <summary>
        ///     Trava a perda do [XmlElement] em ICMS.cs num merge: sem o registro, o grupo deixa de sair
        ///     no XML e nada mais falharia neste repositório.
        /// </summary>
        [TestMethod]
        public void Tipo_esta_registrado_na_choice_do_ICMS()
        {
            var propriedade = typeof(ICMS).GetProperty("TipoICMS");
            var registrado = propriedade
                .GetCustomAttributes(typeof(XmlElementAttribute), false)
                .Cast<XmlElementAttribute>()
                .Any(a => a.ElementName == "ICMSPrevistoPagtoAntecip"
                       && a.Type == typeof(ICMSPrevistoPagtoAntecip));

            Assert.IsTrue(registrado, "O tipo ICMSPrevistoPagtoAntecip precisa estar registrado na choice de ICMS.TipoICMS.");
        }
    }
}

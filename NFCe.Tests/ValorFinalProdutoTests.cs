using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFe.Classes.Informacoes.Detalhe;
using NFe.Classes.Informacoes.Total;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace NFCe.Testes
{
    /// <summary>
    ///     Valor final do produto (preço de gôndola, NT 2026.012): I11d a I17h no item e W01b a W01j no total.
    /// </summary>
    [TestClass]
    public class ValorFinalProdutoTests
    {
        private static XElement Serializar<T>(T valor)
        {
            using (var writer = new StringWriter())
            {
                new XmlSerializer(typeof(T)).Serialize(writer, valor);
                return XElement.Parse(writer.ToString());
            }
        }

        private static string[] Campos(XElement elemento, params string[] nomes)
        {
            return elemento.Elements().Where(e => nomes.Contains(e.Name.LocalName) || e.Name.LocalName.EndsWith("Final") || e.Name.LocalName.EndsWith("Liq"))
                .Select(e => e.Name.LocalName + "=" + e.Value).ToArray();
        }

        [TestMethod]
        public void Pares_saem_logo_depois_do_campo_original()
        {
            var xml = Serializar(new prod
            {
                vProd = 36m,
                vUnComFinal = 13.12345678912m,
                vProdFinal = 39.374m,
                vFrete = 1m,
                vFreteLiq = 0.9m,
                vFreteFinal = 1.1m,
                vSeg = 2m,
                vSegLiq = 1.9m,
                vSegFinal = 2.1m,
                vDesc = 3m,
                vDescLiq = 2.9m,
                vDescFinal = 3.1m,
                vOutro = 4m,
                vOutroLiq = 3.9m,
                vOutroFinal = 4.1m
            });

            CollectionAssert.AreEqual(new[]
            {
                "vProd=36.00", "vUnComFinal=13.1234567891", "vProdFinal=39.37",
                "vFrete=1.00", "vFreteLiq=0.90", "vFreteFinal=1.10",
                "vSeg=2.00", "vSegLiq=1.90", "vSegFinal=2.10",
                "vDesc=3.00", "vDescLiq=2.90", "vDescFinal=3.10",
                "vOutro=4.00", "vOutroLiq=3.90", "vOutroFinal=4.10"
            }, Campos(xml, "vProd", "vFrete", "vSeg", "vDesc", "vOutro"));
        }

        /// <summary>
        ///     Cada par é uma sequência com os dois campos obrigatórios, e o par da despesa exige o campo original.
        /// </summary>
        [TestMethod]
        public void Par_incompleto_ou_sem_o_campo_original_nao_sai()
        {
            var incompletos = new[]
            {
                new prod { vUnComFinal = 13m },
                new prod { vProdFinal = 13m },
                new prod { vFrete = 1m, vFreteLiq = 1m },
                new prod { vFrete = 1m, vFreteFinal = 1m },
                new prod { vFreteLiq = 1m, vFreteFinal = 1m },
                new prod { vSeg = 1m, vSegLiq = 1m },
                new prod { vSeg = 1m, vSegFinal = 1m },
                new prod { vSegLiq = 1m, vSegFinal = 1m },
                new prod { vDesc = 1m, vDescLiq = 1m },
                new prod { vDesc = 1m, vDescFinal = 1m },
                new prod { vDescLiq = 1m, vDescFinal = 1m },
                new prod { vOutro = 1m, vOutroLiq = 1m },
                new prod { vOutro = 1m, vOutroFinal = 1m },
                new prod { vOutroLiq = 1m, vOutroFinal = 1m }
            };

            for (var i = 0; i < incompletos.Length; i++)
                Assert.AreEqual(0, Campos(Serializar(incompletos[i])).Length, "caso " + i);
        }

        [TestMethod]
        public void Totais_saem_na_ordem_do_leiaute()
        {
            var xml = Serializar(new total
            {
                vProdLiqTot = 1m,
                vProdFinalTot = 2m,
                vDescLiqTot = 3m,
                vDescFinalTot = 4m,
                vFreteLiqTot = 5m,
                vFreteFinalTot = 6m,
                vSegLiqTot = 7m,
                vSegFinalTot = 8m,
                vOutroLiqTot = 9m,
                vOutroFinalTot = 10m
            });

            CollectionAssert.AreEqual(new[]
            {
                "vProdLiqTot", "vProdFinalTot", "vDescLiqTot", "vDescFinalTot", "vFreteLiqTot", "vFreteFinalTot",
                "vSegLiqTot", "vSegFinalTot", "vOutroLiqTot", "vOutroFinalTot"
            }, xml.Elements().Select(e => e.Name.LocalName).ToArray());
            Assert.AreEqual(0, Serializar(new total()).Elements().Count());
        }
    }
}

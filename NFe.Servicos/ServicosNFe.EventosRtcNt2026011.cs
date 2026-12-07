using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DFe.Classes.Entidades;
using NFe.Classes.Servicos.Evento;
using NFe.Classes.Servicos.Evento.Informacoes.PagamentoAntecipado;
using NFe.Classes.Servicos.Evento.Informacoes.TributoNaoInternalizado;
using NFe.Classes.Servicos.Tipos;
using NFe.Servicos.Retorno;
using NFe.Utils;

namespace NFe.Servicos
{
    /// <summary>
    ///     Eventos de autor emitente criados pela NT 2026.011 (Eventos RTC): 112124 e 112160. Ficam neste arquivo para
    ///     não crescer o ServicosNFe.cs; usam os mesmos auxiliares dos demais eventos de apuração do IBS/CBS.
    /// </summary>
    public sealed partial class ServicosNFe
    {
        /// <summary>
        ///     Evento 112124 — Declaração de tributo de bem não internalizado em área incentivada (NT 2026.011).
        ///     Autor: emitente da NF-e (fornecedor). Só 1 ativo (não cancelado) por nota.
        /// </summary>
        /// <param name="idLote">Nº do lote</param>
        /// <param name="sequenciaEvento">Sequência do evento</param>
        /// <param name="cpfCnpj">CPF ou CNPJ do autor</param>
        /// <param name="chaveNFe">Chave de acesso da NF-e</param>
        /// <param name="indicadorInternalizacao">indInternalizacao (0 = Não internalizado)</param>
        /// <param name="tributacaoRegularPorItem">gTribRegular por item, só para retificar a NF-e; nulo omite o grupo</param>
        /// <param name="ufAutor">UF do autor</param>
        /// <param name="versaoAplicativo">Versão do aplicativo</param>
        /// <param name="dataHoraEvento">Data e hora do evento</param>
        public async Task<RetornoRecepcaoEvento> RecepcaoEventoDeclaracaoDeTributoDeBemNaoInternalizadoEmAreaIncentivada(int idLote,
            int sequenciaEvento,
            string cpfCnpj,
            string chaveNFe,
            int indicadorInternalizacao,
            List<gTribRegular> tributacaoRegularPorItem,
            Estado? ufAutor = null,
            string versaoAplicativo = null,
            DateTimeOffset? dataHoraEvento = null)
        {
            const ServicoNFe servicoNfe = ServicoNFe.RecepcaoEventoDeclaracaoDeTributoDeBemNaoInternalizadoEmAreaIncentivada;
            const NFeTipoEvento nfeTipoEvento = NFeTipoEvento.TeNfeDeclaracaoDeTributoDeBemNaoInternalizadoEmAreaIncentivada;

            var detalhesEvento = ObterDetalhesEventoDeApuracao(servicoNfe, nfeTipoEvento, versaoAplicativo, ufAutor, out var versao);
            detalhesEvento.indInternalizacao = indicadorInternalizacao;
            detalhesEvento.gTribRegular = tributacaoRegularPorItem;

            var informacoesEventoEnv = ObterInformacoesEventoEnv(sequenciaEvento, chaveNFe, cpfCnpj, versao, cOrgao: Estado.SVRS, dataHoraEvento, nfeTipoEvento, detalhesEvento);
            return await EnviarEObterRetornoRecepcaoEvento(idLote, servicoNfe, deveAssinar: true, ObterEvento(versao, informacoesEventoEnv));
        }

        /// <summary>
        ///     Evento 112160 — Informação de Pagamento Antecipado (NT 2026.011). Autor: emitente da NF-e. Relaciona as
        ///     notas de pagamento antecipado (Nota de Débito tipo 06) aos itens da nota de fornecimento.
        /// </summary>
        /// <param name="idLote">Nº do lote</param>
        /// <param name="sequenciaEvento">Sequência do evento</param>
        /// <param name="cpfCnpj">CPF ou CNPJ do autor</param>
        /// <param name="chaveNFe">Chave de acesso da nota de fornecimento</param>
        /// <param name="pagamentosAntecipadosPorItem">gPagAntecipado por item (1 a 990)</param>
        /// <param name="ufAutor">UF do autor</param>
        /// <param name="versaoAplicativo">Versão do aplicativo</param>
        /// <param name="dataHoraEvento">Data e hora do evento</param>
        public async Task<RetornoRecepcaoEvento> RecepcaoEventoInformacaoDePagamentoAntecipado(int idLote,
            int sequenciaEvento,
            string cpfCnpj,
            string chaveNFe,
            List<gPagAntecipado> pagamentosAntecipadosPorItem,
            Estado? ufAutor = null,
            string versaoAplicativo = null,
            DateTimeOffset? dataHoraEvento = null)
        {
            const ServicoNFe servicoNfe = ServicoNFe.RecepcaoEventoInformacaoDePagamentoAntecipado;
            const NFeTipoEvento nfeTipoEvento = NFeTipoEvento.TeNfeInformacaoDePagamentoAntecipado;

            var detalhesEvento = ObterDetalhesEventoDeApuracao(servicoNfe, nfeTipoEvento, versaoAplicativo, ufAutor, out var versao);
            detalhesEvento.gPagAntecipado = pagamentosAntecipadosPorItem;

            var informacoesEventoEnv = ObterInformacoesEventoEnv(sequenciaEvento, chaveNFe, cpfCnpj, versao, cOrgao: Estado.SVRS, dataHoraEvento, nfeTipoEvento, detalhesEvento);
            return await EnviarEObterRetornoRecepcaoEvento(idLote, servicoNfe, deveAssinar: true, ObterEvento(versao, informacoesEventoEnv));
        }

        private detEvento ObterDetalhesEventoDeApuracao(ServicoNFe servicoNfe, NFeTipoEvento nfeTipoEvento, string versaoAplicativo,
            Estado? ufAutor, out string versao)
        {
            versao = servicoNfe.VersaoServicoParaString(_cFgServico.VersaoRecepcaoEventosDeApuracaoDoIbsECbs);
            return ObterDetalhesEvento(versao, versaoAplicativo, nfeTipoEvento, ufAutor, TipoAutor.taEmpresaEmitente);
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using DFe.Utils;
using NFe.Classes.Informacoes.Identificacao.Tipos;
using NFe.Classes.Servicos.Evento;
using NFe.Classes.Servicos.Tipos;
using NFe.Utils.Enderecos;
using NFe.Utils.Evento;
using NFe.Utils.Excecoes;
using NFe.Utils.Testes.Assinatura;
using NFe.Utils.Validacao;
using Xunit;

namespace NFe.Utils.Testes.Evento
{
    public class EventoApropriacaoCreditoCbsDevolucaoTestes
    {
        private const string ChaveNFeTeste = "35270312345678000199550010000001231123456789";
        private const string CnpjTeste = "12345678000199";
        private const string Descricao211122 = "Solicitação de Apropriação de Crédito de CBS relativo a bens recebidos em devolução de vendas anteriores a janeiro/2027";
        private const string UrlProducao = "https://www.nfe.fazenda.gov.br/NFeRecepcaoEvento4/NFeRecepcaoEvento4.asmx";
        private const string UrlHomologacao = "https://hom1.nfe.fazenda.gov.br/NFeRecepcaoEvento4/NFeRecepcaoEvento4.asmx";

        private static string SchemasDir => Path.Combine(AppContext.BaseDirectory, "Schemas");

        private static evento CriarEvento(TipoAutor tpAutor, params gCreditoCBS[] creditos)
        {
            return new evento
            {
                versao = "1.00",
                infEvento = new infEventoEnv
                {
                    Id = Extevento.ObterId(NFeTipoEvento.TeNfeApropriacaoCreditoCbsDevolucaoNFe, ChaveNFeTeste, 1),
                    cOrgao = Estado.AN,
                    tpAmb = TipoAmbiente.Homologacao,
                    CNPJ = CnpjTeste,
                    chNFe = ChaveNFeTeste,
                    dhEvento = new DateTimeOffset(2027, 3, 10, 10, 0, 0, TimeSpan.FromHours(-3)),
                    tpEvento = NFeTipoEvento.TeNfeApropriacaoCreditoCbsDevolucaoNFe,
                    nSeqEvento = 1,
                    verEvento = "1.00",
                    detEvento = new detEvento
                    {
                        versao = "1.00",
                        descEvento = NFeTipoEvento.TeNfeApropriacaoCreditoCbsDevolucaoNFe.Descricao(),
                        cOrgaoAutor = Estado.SP,
                        tpAutor = tpAutor,
                        verAplic = "1.0",
                        gCreditoCBS = creditos.ToList()
                    }
                }
            };
        }

        private static string XmlDoLoteAssinado(evento evento, bool removerAcentos)
        {
            using (var certificado = CertificadoDeTeste.CriarEmMemoria())
            {
                evento.Assina(certificado, removerAcentos: removerAcentos);
            }

            var xml = new envEvento { versao = "1.00", idLote = 1, evento = new List<evento> { evento } }.ObterXmlString();
            return removerAcentos ? xml.RemoverAcentosPreservandoDescEvento() : xml;
        }

        private static string[] Validar(string xml)
        {
            return Validador.Valida(ServicoNFe.RecepcaoEventoApropriacaoCreditoCbsDevolucaoNFe, VersaoServico.Versao100, xml, pathSchema: SchemasDir);
        }

        [Theory]
        [InlineData(TipoAutor.taEmpresaEmitente, "1", false)]
        [InlineData(TipoAutor.taEmpresaEmitente, "1", true)]
        [InlineData(TipoAutor.taEmpresaDestinataria, "2", false)]
        [InlineData(TipoAutor.taEmpresaDestinataria, "2", true)]
        public void Valida_Evento211122Assinado_ValidaContraSchemaOficial(TipoAutor tpAutor, string codigo, bool removerAcentos)
        {
            var xml = XmlDoLoteAssinado(CriarEvento(tpAutor,
                new gCreditoCBS { nItem = 1, vCredCBS = 92.5m }, new gCreditoCBS { nItem = 2, vCredCBS = 10m }), removerAcentos);

            Assert.Empty(Validar(xml));
            Assert.Contains("<descEvento>" + Descricao211122 + "</descEvento>", xml);
            Assert.Contains("<cOrgao>91</cOrgao>", xml);
            Assert.Contains("<tpAutor>" + codigo + "</tpAutor>", xml);
            Assert.Contains("<gCreditoCBS nItem=\"1\"><vCredCBS>92.50</vCredCBS></gCreditoCBS><gCreditoCBS nItem=\"2\"><vCredCBS>10.00</vCredCBS></gCreditoCBS>", xml);
        }

        [Fact]
        public void Valida_Evento211122SemItem_LancaValidacaoSchemaException()
        {
            var xml = XmlDoLoteAssinado(CriarEvento(TipoAutor.taEmpresaEmitente), false);

            Assert.DoesNotContain("gCreditoCBS", xml);
            Assert.Throws<ValidacaoSchemaException>(() => Validar(xml));
        }

        [Fact]
        public void Valida_Evento211122ComItemRepetido_LancaValidacaoSchemaException()
        {
            var xml = XmlDoLoteAssinado(CriarEvento(TipoAutor.taEmpresaEmitente,
                new gCreditoCBS { nItem = 1, vCredCBS = 1m }, new gCreditoCBS { nItem = 1, vCredCBS = 2m }), false);

            Assert.Throws<ValidacaoSchemaException>(() => Validar(xml));
        }

        [Fact]
        public void Desserializar_Evento211122_PreservaItens()
        {
            var xml = CriarEvento(TipoAutor.taEmpresaDestinataria, new gCreditoCBS { nItem = 3, vCredCBS = 7.65m }).ObterXmlString();

            var lido = FuncoesXml.XmlStringParaClasse<evento>(xml);

            Assert.Equal(NFeTipoEvento.TeNfeApropriacaoCreditoCbsDevolucaoNFe, lido.infEvento.tpEvento);
            var item = Assert.Single(lido.infEvento.detEvento.gCreditoCBS);
            Assert.Equal(3, item.nItem);
            Assert.Equal(7.65m, item.vCredCBS);
        }

        [Theory]
        [InlineData(ServicoNFe.RecepcaoEventoApropriacaoCreditoCbsDevolucaoNFe)]
        [InlineData(ServicoNFe.RecepcaoEventoCancelamentoEventoANNFe)]
        public void ObterUrlServico_ResolveParaAmbienteNacionalEmTodaUf(ServicoNFe servico)
        {
            foreach (var uf in new[] { Estado.SP, Estado.CE, Estado.RS, Estado.MA, Estado.MG, Estado.AN })
            {
                Assert.Equal(UrlProducao, Url(servico, uf, TipoAmbiente.Producao));
                Assert.Equal(UrlHomologacao, Url(servico, uf, TipoAmbiente.Homologacao));
            }
        }

        [Fact]
        public void ObterUrlServico_CancelamentoDosDemaisEventos_SegueNaSvrs()
        {
            Assert.Equal("https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx",
                Url(ServicoNFe.RecepcaoEventoCancelamentoEventoNFe, Estado.SP, TipoAmbiente.Producao));
        }

        [Fact]
        public void ServicoNFe_NovosServicos_FicamNoFinalDoEnum()
        {
            var anterior = (int)ServicoNFe.RecepcaoEventoAtualizacaoPrevisaoEntregaNFe;

            Assert.Equal(anterior + 1, (int)ServicoNFe.RecepcaoEventoApropriacaoCreditoCbsDevolucaoNFe);
            Assert.Equal(anterior + 2, (int)ServicoNFe.RecepcaoEventoCancelamentoEventoANNFe);
            Assert.Equal(Enum.GetValues(typeof(ServicoNFe)).Cast<int>().Max(), (int)ServicoNFe.RecepcaoEventoCancelamentoEventoANNFe);
        }

        private static string Url(ServicoNFe servico, Estado uf, TipoAmbiente ambiente)
        {
            return Enderecador.ObterUrlServico(servico, new ConfiguracaoServico
            {
                DefineVersaoServicosAutomaticamente = true,
                ModeloDocumento = ModeloDocumento.NFe,
                tpEmis = TipoEmissao.teNormal,
                VersaoLayout = VersaoServico.Versao400,
                cUF = uf,
                tpAmb = ambiente
            });
        }
    }
}

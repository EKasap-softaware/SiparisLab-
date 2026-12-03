namespace SiparisLab.Mcp.Istemci;

// Api'nin SiparisYaniti sözleşmesinin istemci tarafı. MCP projesi Api projesine referans vermez:
// dışarıdan herhangi bir istemci gibi yalnızca HTTP ile konuşur.
public record SiparisBilgisi(Guid Id, string MusteriAdi, decimal Tutar, string Durum, DateTime OlusturmaTarihi);

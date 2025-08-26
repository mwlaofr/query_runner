import React, { useEffect, useState } from "react";
import { getExecutionHistory } from "../services/api";

type RawHistoryItem = { [k: string]: any };

const parseBool = (v: any): boolean => {
  if (v === true || v === 1) return true;
  if (v === false || v === 0) return false;
  if (typeof v === "string") {
    const s = v.trim().toLowerCase();
    if (s === "true" || s === "1") return true;
    if (s === "false" || s === "0") return false;
  }
  return Boolean(v);
};

const HistoryPage: React.FC = () => {
  const [history, setHistory] = useState<RawHistoryItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchHistory = async () => {
      try {
        const res = await getExecutionHistory();
        console.log("Executions history response:", res.data);
        setHistory(res.data);
      } catch (err: any) {
        console.error("Erro ao carregar histórico:", err);
        setError(
          err.response?.data || err.message || "Erro ao carregar histórico."
        );
      } finally {
        setLoading(false);
      }
    };

    fetchHistory();
  }, []);

  if (loading) return <p style={{ padding: 20 }}>Carregando histórico...</p>;
  if (error) return <p style={{ padding: 20, color: "red" }}>Erro: {error}</p>;

  return (
    <div style={{ padding: 20 }}>
      <h2>Histórico de Execuções</h2>

      {history.length === 0 ? (
        <p>Nenhuma execução encontrada.</p>
      ) : (
        <table
          style={{ width: "100%", borderCollapse: "collapse", marginTop: 12 }}
        >
          <thead>
            <tr style={{ background: "#f5f5f5", textAlign: "left" }}>
              <th style={th}>ID</th>
              <th style={th}>Usuário</th>
              <th style={th}>Conexão</th>
              <th style={th}>Query</th>
              <th style={th}>Executado em</th>
              <th style={th}>Status</th>
              <th style={th}>Mensagem de erro</th>
            </tr>
          </thead>
          <tbody>
            {history.map((item: RawHistoryItem, idx) => {
              const id = item.id ?? item.Id ?? idx;
              const userId = item.userId ?? item.user_id ?? item.UserId ?? "-";
              const connectionName =
                item.connectionName ??
                item.connection_name ??
                item.ConnectionName ??
                "-";
              const queryUsed =
                item.queryUsed ??
                item.query_used ??
                item.QueryUsed ??
                item.queryName ??
                "-";
              const executedAtRaw =
                item.executedAt ??
                item.executed_at ??
                item.ExecutedAt ??
                item.executed_at_utc;
              // interpretar success/status/typo
              const rawSuccess =
                item.success ?? item.status ?? item.sucess ?? false;
              const success = parseBool(rawSuccess);
              const errorMessage =
                item.errorMessage ?? item.error_message ?? item.error ?? "";

              // format date com fallback
              let executedAtDisplay = "-";
              if (executedAtRaw) {
                const dt = new Date(executedAtRaw);
                if (!isNaN(dt.getTime())) {
                  executedAtDisplay = dt.toLocaleString("pt-BR");
                } else {
                  executedAtDisplay = String(executedAtRaw);
                }
              }

              return (
                <tr
                  key={`${id}-${idx}`}
                  style={{ borderBottom: "1px solid #eee" }}
                >
                  <td style={td}>{id}</td>
                  <td style={td}>{userId}</td>
                  <td style={td}>{connectionName}</td>
                  <td style={td}>{queryUsed}</td>
                  <td style={td}>{executedAtDisplay}</td>
                  <td
                    style={{
                      ...td,
                      color: success ? "green" : "red",
                      fontWeight: 600,
                    }}
                  >
                    {success ? "Sucesso" : "Falha"}
                  </td>
                  <td style={td}>{errorMessage || "-"}</td>
                </tr>
              );
            })}
          </tbody>
        </table>
      )}
    </div>
  );
};

const th: React.CSSProperties = {
  padding: "8px 10px",
  borderBottom: "1px solid #ddd",
  fontSize: 14,
};

const td: React.CSSProperties = {
  padding: "8px 10px",
  verticalAlign: "top",
  fontSize: 13,
};

export default HistoryPage;

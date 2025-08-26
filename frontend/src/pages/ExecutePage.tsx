import React, { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import Autocomplete from "@mui/material/Autocomplete";
import TextField from "@mui/material/TextField";
import Button from "@mui/material/Button";
import Box from "@mui/material/Box";
import {
  getSavedQueries,
  listConnections,
  executeQueries,
  createConnection,
  saveQuery,
} from "../services/api";
import {
  Checkbox,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  FormControlLabel,
} from "@mui/material";

const ExecutePage: React.FC = () => {
  const [queries, setQueries] = useState<any[]>([]);
  const [connections, setConnections] = useState<any[]>([]);
  const [selectedQueries, setSelectedQueries] = useState<any[]>([]);
  const [selectedConnections, setSelectedConnections] = useState<any[]>([]);
  const [emails, setEmails] = useState<string[]>([]);
  const [openQueryDialog, setOpenQueryDialog] = useState(false);
  const [newQuery, setNewQuery] = useState({ name: "", sql: "" });
  const navigate = useNavigate();

  useEffect(() => {
    getSavedQueries()
      .then((res) => setQueries(res.data))
      .catch((err) => console.error("Erro ao buscar queries:", err));

    listConnections()
      .then((res) => setConnections(res.data))
      .catch((err) => console.error("Erro ao buscar conexões:", err));
  }, []);

  const handleAddQuery = () => {
    setNewQuery({ name: "", sql: "" }); // limpa campos
    setOpenQueryDialog(true);
  };
  const handleSaveQuery = () => {
    if (!newQuery.name.trim() || !newQuery.sql.trim()) {
      alert("Preencha o nome e o SQL da query.");
      return;
    }

    saveQuery(newQuery)
      .then(() => {
        alert("✅ Query salva com sucesso!");
        setOpenQueryDialog(false);
        // Recarrega a lista de queries atualizada
        getSavedQueries().then((res) => setQueries(res.data));
      })
      .catch((err) => {
        alert("Erro ao salvar query: " + (err.response?.data || err.message));
      });
  };

  const [openConnDialog, setOpenConnDialog] = useState(false);
  const [newConnection, setNewConnection] = useState({
    name: "",
    host: "",
    username: "",
    password: "",
    vpn: "GCP",
    org: false,
    sqlServer: false,
  });
  const handleAddConnection = () => {
    setOpenConnDialog(true);
  };

  const handleSaveConnection = () => {
    const connString = `Host=${newConnection.host};Database=${newConnection.name};Username=${newConnection.username};Password=${newConnection.password};`;

    const payload = {
      ...newConnection,
      connectionString: connString,
    };

    createConnection(payload)
      .then(() => {
        alert("✅ Conexão cadastrada com sucesso!");
        setOpenConnDialog(false);
        listConnections().then((res) => setConnections(res.data));
      })
      .catch((err) => {
        alert("Erro ao criar conexão: " + (err.response?.data || err.message));
      });
  };

  const handleExecute = () => {
    if (selectedQueries.length === 0 || selectedConnections.length === 0) {
      alert("Selecione pelo menos uma query e uma conexão.");
      return;
    }

    const data = {
      queryIds: selectedQueries.map((q) => q.id),
      connectionIds: selectedConnections.map((c) => c.id),
      emails: emails.length > 0 ? emails : undefined,
    };

    executeQueries(data)
      .then((res) => {
        alert(res.data); // mensagem do backend
      })
      .catch((err) => {
        console.error("Erro ao executar queries:", err);
        alert("Erro ao executar queries.");
      });
  };

  return (
    <Box sx={{ maxWidth: 600, mx: "auto", p: 2 }}>
      <h2>Executar Consulta</h2>

      <Box sx={{ display: "flex", alignItems: "center", mb: 3 }}>
        <Autocomplete
          multiple
          options={queries}
          getOptionLabel={(option) => option.name}
          value={selectedQueries}
          onChange={(event, newValue) => setSelectedQueries(newValue)}
          renderInput={(params) => (
            <TextField
              {...params}
              label="Queries"
              placeholder="Selecione queries"
            />
          )}
          sx={{ flexGrow: 1, mr: 1, width: "100%" }}
        />
        <Button variant="outlined" onClick={handleAddQuery} sx={{ width: 130 }}>
          + Nova Query
        </Button>
        <Dialog
          open={openQueryDialog}
          onClose={() => setOpenQueryDialog(false)}
        >
          <DialogTitle>Nova Query</DialogTitle>
          <DialogContent
            sx={{ display: "flex", flexDirection: "column", gap: 2 }}
          >
            <TextField
              label="Nome da Query"
              value={newQuery.name}
              onChange={(e) =>
                setNewQuery({ ...newQuery, name: e.target.value })
              }
            />
            <TextField
              label="SQL"
              multiline
              minRows={4}
              value={newQuery.sql}
              onChange={(e) =>
                setNewQuery({ ...newQuery, sql: e.target.value })
              }
            />
          </DialogContent>
          <DialogActions>
            <Button onClick={() => setOpenQueryDialog(false)}>Cancelar</Button>
            <Button variant="contained" onClick={handleSaveQuery}>
              Salvar
            </Button>
          </DialogActions>
        </Dialog>
      </Box>

      <Box sx={{ display: "flex", alignItems: "center", mb: 3 }}>
        <Autocomplete
          multiple
          options={connections}
          getOptionLabel={(option) => option.name}
          value={selectedConnections}
          onChange={(event, newValue) => setSelectedConnections(newValue)}
          renderInput={(params) => (
            <TextField
              {...params}
              label="Conexões"
              placeholder="Selecione conexões"
            />
          )}
          sx={{ flexGrow: 1, mr: 1, width: "100%" }}
        />
        <Button
          variant="outlined"
          onClick={handleAddConnection}
          sx={{ width: 130 }}
        >
          + Nova Conexão
        </Button>
      </Box>

      <Box sx={{ mb: 3 }}>
        <Autocomplete
          multiple
          freeSolo
          options={[]}
          value={emails}
          onChange={(event, newValue) => setEmails(newValue)}
          renderInput={(params) => (
            <TextField
              {...params}
              label="E-mails"
              placeholder="Digite e pressione Enter"
            />
          )}
        />
      </Box>

      <Button variant="contained" color="primary" onClick={handleExecute}>
        Executar
      </Button>

      <Button
        variant="outlined"
        color="secondary"
        onClick={() => navigate("/history")}
        sx={{ ml: 2 }}
      >
        Ver Histórico
      </Button>

      <Dialog open={openConnDialog} onClose={() => setOpenConnDialog(false)}>
        <DialogTitle>Nova Conexão</DialogTitle>
        <DialogContent
          sx={{ display: "flex", flexDirection: "column", gap: 2 }}
        >
          <TextField
            label="Nome"
            value={newConnection.name}
            onChange={(e) =>
              setNewConnection({ ...newConnection, name: e.target.value })
            }
          />
          <TextField
            label="VPN"
            value={newConnection.vpn}
            onChange={(e) =>
              setNewConnection({ ...newConnection, vpn: e.target.value })
            }
          />
          <FormControlLabel
            control={
              <Checkbox
                checked={newConnection.org}
                onChange={(e) =>
                  setNewConnection({ ...newConnection, org: e.target.checked })
                }
              />
            }
            label="Organização"
          />
          <FormControlLabel
            control={
              <Checkbox
                checked={newConnection.sqlServer}
                onChange={(e) =>
                  setNewConnection({
                    ...newConnection,
                    sqlServer: e.target.checked,
                  })
                }
              />
            }
            label="SQL Server"
          />
          <TextField
            label="Host"
            value={newConnection.host}
            onChange={(e) =>
              setNewConnection({ ...newConnection, host: e.target.value })
            }
          />
          <TextField
            label="Usuário"
            value={newConnection.username}
            onChange={(e) =>
              setNewConnection({ ...newConnection, username: e.target.value })
            }
          />
          <TextField
            label="Senha"
            type="password"
            value={newConnection.password}
            onChange={(e) =>
              setNewConnection({ ...newConnection, password: e.target.value })
            }
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setOpenConnDialog(false)}>Cancelar</Button>
          <Button variant="contained" onClick={handleSaveConnection}>
            Salvar
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
};

export default ExecutePage;

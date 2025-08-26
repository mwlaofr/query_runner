import React, { useState } from "react";
import { login, register } from "../services/auth";
import { useNavigate } from "react-router-dom";
import { Box, Button, TextField, Typography, Alert } from "@mui/material";

const AuthPage: React.FC = () => {
  const [name, setName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [isRegister, setIsRegister] = useState(false);
  const [error, setError] = useState("");
  const navigate = useNavigate();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError("");

    try {
      if (isRegister) {
        const message = await register(name, email, password);
        alert(message);
        setIsRegister(false);
      } else {
        const user = await login(email, password);
        alert(`Bem-vindo, ${user.name}`);
        navigate("/home");
      }
    } catch (err: any) {
      const msg = err.response?.data?.error || "Erro ao autenticar";
      setError(msg);
    }
  };

  return (
    <Box
      maxWidth={400}
      mx="auto"
      mt={8}
      px={3}
      py={4}
      boxShadow={3}
      borderRadius={2}
      component="form"
      onSubmit={handleSubmit}
    >
      <Typography variant="h5" mb={3} textAlign="center">
        {isRegister ? "Criar conta" : "Login"}
      </Typography>

      {isRegister && (
        <TextField
          label="Nome"
          value={name}
          onChange={(e) => setName(e.target.value)}
          fullWidth
          required
          margin="normal"
        />
      )}

      <TextField
        label="E-mail"
        type="email"
        value={email}
        onChange={(e) => setEmail(e.target.value)}
        fullWidth
        required
        margin="normal"
      />

      <TextField
        label="Senha"
        type="password"
        value={password}
        onChange={(e) => setPassword(e.target.value)}
        fullWidth
        required
        margin="normal"
      />

      {error && (
        <Alert severity="error" sx={{ mt: 2 }}>
          {error}
        </Alert>
      )}

      <Box mt={3} display="flex" justifyContent="space-between" gap={2}>
        <Button variant="contained" type="submit" fullWidth size="large">
          {isRegister ? "Registrar" : "Entrar"}
        </Button>

        <Button
          variant="outlined"
          onClick={() => setIsRegister(!isRegister)}
          fullWidth
          size="large"
        >
          {isRegister ? "Já tenho conta" : "Criar conta"}
        </Button>
      </Box>
    </Box>
  );
};

export default AuthPage;

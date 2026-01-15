import { useState } from "react";
import {
  Card,
  CardContent,
  Typography,
  TextField,
  Stack,
  Alert,
} from "@mui/material";
import { LoadingButton } from "@mui/lab";

import { pessoaService } from "../services/pessoaService";
import { extrairMensagemErro } from "../api/apiError";

interface Props {
  onCreated: () => void;
}
/**
 * Formulário responsável pelo cadastro de pessoas.
 *
 * Funcionalidades:
 * - Criação de pessoas com nome e idade
 * - Exibição de mensagens de erro da API
 * - Feedback visual de carregamento
 */
export default function PessoaForm({ onCreated }: Props) {
  const [nome, setNome] = useState("");
  const [idade, setIdade] = useState<number | "">("");
  const [erro, setErro] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  async function salvar() {
    setErro(null);
    setIsLoading(true);

    try {
      await pessoaService.criar({
        nome,
        idade: Number(idade),
      });

      setNome("");
      setIdade("");
      onCreated();
    } catch (e) {
      setErro(extrairMensagemErro(e));
    } finally {
      setIsLoading(false);
    }
  }

  return (
    <Card>
      <CardContent>
        <Typography variant="h6" gutterBottom>
          Cadastrar Pessoa
        </Typography>

        <Stack spacing={2}>
          {erro && <Alert severity="error">{erro}</Alert>}

          <TextField
            label="Nome"
            value={nome}
            onChange={(e) => setNome(e.target.value)}
            fullWidth
            disabled={isLoading}
          />

          <TextField
            label="Idade"
            type="number"
            value={idade}
            onChange={(e) => setIdade(Number(e.target.value))}
            fullWidth
            disabled={isLoading}
          />

          <LoadingButton
            variant="contained"
            onClick={salvar}
            loading={isLoading}
          >
            Salvar
          </LoadingButton>
        </Stack>
      </CardContent>
    </Card>
  );
}

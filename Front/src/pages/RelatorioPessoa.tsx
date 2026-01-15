import { useEffect, useState } from "react";
import {
  Typography,
  Card,
  CardContent,
  Stack,
  Select,
  MenuItem,
  FormControl,
  InputLabel,
  Checkbox,
  FormControlLabel,
  Divider,
} from "@mui/material";
import { pessoaService } from "../services/pessoaService";
import { relatorioService } from "../services/relatorioService";
import type { Pessoa } from "../types/Pessoa";
import type { PessoaCategoriaTotais } from "../types/PessoaCategoriaTotais";
/**
 * Página responsável pela exibição de relatórios financeiros por pessoa.
 *
 * Funcionalidades:
 * - Seleção de uma pessoa
 * - Exibição automática do resumo geral (receitas, despesas e saldo)
 * - Exibição opcional do detalhamento de gastos por categoria
 */
export default function RelatorioPessoa() {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [pessoaSelecionada, setPessoaSelecionada] = useState<number | "">("");
  const [detalhado, setDetalhado] = useState(false);
  const [porCategoria, setPorCategoria] = useState<PessoaCategoriaTotais[]>([]);
  const [resumo, setResumo] = useState<{
  totalReceitas: number;
  totalDespesas: number;
  saldo: number;
} | null>(null);
  useEffect(() => {
    pessoaService.listar().then(setPessoas);
  }, []);

useEffect(() => {
  if (!pessoaSelecionada) return;

  relatorioService
    .totaisPorPessoa(Number(pessoaSelecionada))
    .then(setResumo);
}, [pessoaSelecionada]);

 useEffect(() => { if (!detalhado || !pessoaSelecionada) return; 
  relatorioService .totaisPorCategoriaPessoa(Number(pessoaSelecionada)).then(setPorCategoria); },
   [detalhado, pessoaSelecionada]);

  return (
    <>
      <Typography variant="h4" gutterBottom>
        Relatório por Pessoa
      </Typography>

      <Stack spacing={3} maxWidth={700}>
        <FormControl fullWidth>
          <InputLabel>Pessoa</InputLabel>
          <Select
            value={pessoaSelecionada}
            label="Pessoa"
            onChange={(e) => setPessoaSelecionada(Number(e.target.value))}
          >
            {pessoas.map((p) => (
              <MenuItem key={p.id} value={p.id}>
                {p.nome}
              </MenuItem>
            ))}
          </Select>
        </FormControl>

        {pessoaSelecionada !== "" && (
          <FormControlLabel
            control={
              <Checkbox
                checked={detalhado}
                onChange={(e) => setDetalhado(e.target.checked)}
              />
            }
            label="Exibir relatório detalhado por categoria"
          />
        )}

        {resumo && (
        <Card>
          <CardContent>
            <Typography variant="h6" gutterBottom>
              Resumo Geral
            </Typography>

            <Typography color="success.main">
              Receitas: R$ {resumo.totalReceitas.toFixed(2)}
            </Typography>

            <Typography color="error.main">
              Despesas: R$ {resumo.totalDespesas.toFixed(2)}
            </Typography>

            <Typography
              sx={{
                mt: 1,
                fontWeight: "bold",
                color: resumo.saldo >= 0 ? "success.main" : "error.main",
              }}
            >
              Saldo: R$ {resumo.saldo.toFixed(2)}
            </Typography>
          </CardContent>
        </Card>
      )}

        {detalhado && porCategoria.length > 0 && (
          <Card>
            <CardContent>
              <Typography variant="h6" gutterBottom>
                Gastos por Categoria
              </Typography>

              {porCategoria.map((c, index) => (
                <div key={c.categoriaId}>
                  <Typography fontWeight="bold">
                    {c.categoria}
                  </Typography>

                        {c.totalReceitas > 0 && (
                    <Typography color="success.main">
                      Receitas: R$ {c.totalReceitas.toFixed(2)}
                    </Typography>
                  )}

                      {c.totalDespesas > 0 && (
                        <Typography color="error.main">
                          Despesas: R$ {c.totalDespesas.toFixed(2)}
                        </Typography>
                      )}

                  <Typography
                    sx={{
                      mb: 1,
                      fontWeight: "bold",
                      color: c.saldo >= 0 ? "success.main" : "error.main",
                    }}
                  >
                    Saldo: R$ {c.saldo.toFixed(2)}
                  </Typography>

                  {index < porCategoria.length - 1 && <Divider />}
                </div>
              ))}
            </CardContent>
          </Card>
        )}
      </Stack>
    </>
  );
}

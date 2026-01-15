import { useEffect, useState } from "react";
import { Typography, List, ListItem, ListItemText, Divider } from "@mui/material";
import { transacaoService } from "../services/transacoesService";
import type { Transacao } from "../types/Transacao";
import GridForm from "../components/GridForm";
import TransacaoForm from "../components/TransacoesForm";

/**
 * Página responsável pelo gerenciamento de transações financeiras.
 *
 * Funcionalidades:
 * - Listar transações registradas
 * - Criar novas transações
 */

export default function Transacoes() {
  const [transacoes, setTransacoes] = useState<Transacao[]>([]);

  function carregar() {
    transacaoService.listar().then(setTransacoes);
  }

  useEffect(() => {
    carregar();
  }, []);

  return (
    <GridForm
      title="Transações"
      form={<TransacaoForm onCreated={carregar} />}
      list={
        <>
          <Typography variant="h6" gutterBottom>
            Transações Registradas
          </Typography>

          <List>
            {transacoes.map((t, index) => (
              <div key={t.id}>
                <ListItem>
                  <ListItemText
                    primary={`${t.descricao} — R$ ${t.valor}`}
                    secondary={`${t.pessoa} | ${t.categoria}`}
                  />
                </ListItem>

                {index < transacoes.length - 1 && <Divider />}
              </div>
            ))}
          </List>
        </>
      }
    />
  );
}

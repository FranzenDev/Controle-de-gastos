import { Typography, Card, CardContent } from "@mui/material";
import Grid from "@mui/material/Grid";
import type { ReactNode } from "react";

interface Props {
  title: string;
  form: ReactNode;
  list: ReactNode;
}
/**
 * Componente de layout reutilizável.
 *
 * Responsável por padronizar telas que possuem:
 * - Um formulário à esquerda
 * - Uma listagem à direita
 */

export default function GridForm({ title, form, list }: Props) {
  return (
    <>
      <Typography variant="h4" gutterBottom>
        {title}
      </Typography>

      <Grid container spacing={3}>
        <Grid size={4}>
          <Card>
            <CardContent>{form}</CardContent>
          </Card>
        </Grid>

        <Grid size={8}>
          <Card>
            <CardContent>{list}</CardContent>
          </Card>
        </Grid>
      </Grid>
    </>
  );
}

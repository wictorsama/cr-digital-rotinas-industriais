import { Route, Routes } from 'react-router'
import { Layout } from './componentes/Layout'
import { Escalonamentos } from './telas/Escalonamentos'
import { Fabrica } from './telas/Fabrica'
import { Painel } from './telas/Painel'
import { Piaps } from './telas/Piaps'
import { ResumoReuniao } from './telas/ResumoReuniao'
import { Reunioes } from './telas/Reunioes'

export function App() {
  return (
    <Layout>
      <Routes>
        <Route path="/" element={<Painel />} />
        <Route path="/fabrica" element={<Fabrica />} />
        <Route path="/reunioes" element={<Reunioes />} />
        <Route path="/reunioes/:id" element={<ResumoReuniao />} />
        <Route path="/piaps" element={<Piaps />} />
        <Route path="/escalonamentos" element={<Escalonamentos />} />
        <Route path="*" element={<p className="estado">Página não encontrada.</p>} />
      </Routes>
    </Layout>
  )
}

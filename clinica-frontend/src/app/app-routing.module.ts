import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CadastroPacienteComponent } from './pages/cadastro-paciente/cadastro-paciente.component';
import { FilaEsperaComponent } from './pages/fila-espera/fila-espera.component';
import { TriagemComponent } from './pages/triagem/triagem.component';


const routes: Routes = [
  { path: 'cadastro', component: CadastroPacienteComponent },
  { path: 'triagem', component: TriagemComponent },
  { path: 'fila', component: FilaEsperaComponent },
  { path: '', redirectTo: 'cadastro', pathMatch: 'full' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }

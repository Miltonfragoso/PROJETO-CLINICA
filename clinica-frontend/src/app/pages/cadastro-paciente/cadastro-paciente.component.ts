import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';

interface Paciente {
  id?: number;
  nome: string;
  telefone: string;
  sexo: string;
  email: string;
}

@Component({
  selector: 'app-cadastro-paciente',
  templateUrl: './cadastro-paciente.component.html',
  styleUrls: ['./cadastro-paciente.component.scss']
})
export class CadastroPacienteComponent implements OnInit {
  pacientes: Paciente[] = [];
  paciente: Paciente = { nome: '', telefone: '', sexo: '', email: '' };

  constructor(private http: HttpClient) {}

  ngOnInit() {
    this.carregarPacientes();
  }

  carregarPacientes() {
    this.http.get<Paciente[]>('/api/paciente').subscribe({
      next: (res) => (this.pacientes = res),
      error: (err) => console.error('Erro ao carregar pacientes:', err)
    });
  }

  salvar() {
    if (this.paciente.id) {
      // Atualizar paciente existente
      this.http.put(`/api/paciente/${this.paciente.id}`, this.paciente).subscribe({
        next: () => {
          alert('Paciente atualizado com sucesso!');
          this.paciente = { nome: '', telefone: '', sexo: '', email: '' };
          this.carregarPacientes();
        },
        error: (err) => {
          console.error(err);
          alert('Erro ao atualizar paciente.');
        }
      });
    } else {
      // Novo paciente
      this.http.post('/api/paciente', this.paciente).subscribe({
        next: () => {
          alert('Cadastro realizado com sucesso!');
          this.paciente = { nome: '', telefone: '', sexo: '', email: '' };
          this.carregarPacientes();
        },
        error: (err) => {
          console.error(err);
          alert('Erro ao cadastrar paciente.');
        }
      });
    }
  }

  editar(p: Paciente) {
    this.paciente = { ...p };
  }

  cancelarEdicao() {
    this.paciente = { nome: '', telefone: '', sexo: '', email: '' };
  }

  excluir(id?: number) {
    if (!id) return;

    if (confirm('Deseja realmente excluir este paciente? Isso também removerá triagens e atendimentos relacionados.')) {
      this.http.delete(`/api/paciente/${id}`).subscribe({
        next: () => {
          alert('Paciente excluído com sucesso!');
          this.carregarPacientes();
        },
        error: (err) => {
          console.error(err);
          alert('Erro ao excluir paciente.');
        }
      });
    }
  }
}

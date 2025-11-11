import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';

interface AtendimentoFila {
  atendimentoId: number;
  numeroSequencial: number;
  nomePaciente: string;
  telefone: string;
  status: string;
  triagem?: {
    especialidade: string;
  };
}

@Component({
  selector: 'app-fila-espera',
  templateUrl: './fila-espera.component.html',
  styleUrls: ['./fila-espera.component.scss']
})
export class FilaEsperaComponent implements OnInit {
  fila: AtendimentoFila[] = [];
  editando: AtendimentoFila = {
    atendimentoId: 0,
    numeroSequencial: 0,
    nomePaciente: '',
    telefone: '',
    status: '',
    triagem: { especialidade: '' }
  };

  constructor(private http: HttpClient) {}

  ngOnInit() {
    this.carregarFila();
  }

  carregarFila() {
    this.http.get<AtendimentoFila[]>('/api/filaespera').subscribe({
      next: (res) => (this.fila = res),
      error: (err) => console.error('Erro ao carregar fila:', err)
    });
  }

  chamarPaciente(item: AtendimentoFila) {
    this.http.put(`/api/filaespera/${item.atendimentoId}/status`, '"Em atendimento"', {
      headers: { 'Content-Type': 'application/json' }
    }).subscribe({
      next: () => {
        alert(`🩺 Paciente ${item.nomePaciente} foi chamado para atendimento!`);
        this.carregarFila();
      },
      error: (err) => console.error('Erro ao chamar paciente:', err)
    });
  }


  editar(item: AtendimentoFila) {
    this.editando = { ...item };
  }

  salvarEdicao() {
    if (!this.editando) return;

    this.http.put(`/api/filaespera/${this.editando.atendimentoId}`, this.editando).subscribe({
      next: () => {
        this.editando = {
          atendimentoId: 0,
          numeroSequencial: 0,
          nomePaciente: '',
          telefone: '',
          status: '',
          triagem: { especialidade: '' }
        };
        this.carregarFila();
      },
      error: (err) => console.error('Erro ao salvar edição:', err)
    });
  }

  cancelarEdicao() {
    this.editando = {
      atendimentoId: 0,
      numeroSequencial: 0,
      nomePaciente: '',
      telefone: '',
      status: '',
      triagem: { especialidade: '' }
    };
  }

  excluir(item: AtendimentoFila) {
    if (confirm(`Deseja excluir o paciente ${item.nomePaciente}?`)) {
      this.http.delete(`/api/filaespera/${item.atendimentoId}`).subscribe({
        next: () => this.carregarFila(),
        error: (err) => console.error('Erro ao excluir paciente:', err)
      });
    }
  }
}

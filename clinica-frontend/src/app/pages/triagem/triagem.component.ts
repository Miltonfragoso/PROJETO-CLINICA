import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';

interface Triagem {
  pacienteId: number;
  sintomas: string;
  pressaoArterial: string;
  peso: number;
  altura: number;
  especialidade: string;
}

@Component({
  selector: 'app-triagem',
  templateUrl: './triagem.component.html',
  styleUrls: ['./triagem.component.scss']
})
export class TriagemComponent {
  triagem: Triagem = {
    pacienteId: 0,
    sintomas: '',
    pressaoArterial: '',
    peso: 0,
    altura: 0,
    especialidade: ''
  };

  pacientes: any[] = [];

  constructor(private http: HttpClient) {
    this.carregarPacientes();
  }

  carregarPacientes() {
    this.http.get('/api/paciente').subscribe((data: any) => {
      this.pacientes = data;
    });
  }

  registrarTriagem() {
    this.http.post('/api/triagem', this.triagem).subscribe(res => {
      alert('Triagem registrada com sucesso!');
      this.triagem = { pacienteId: 0, sintomas: '', pressaoArterial: '', peso: 0, altura: 0, especialidade: '' };
    });
  }
}

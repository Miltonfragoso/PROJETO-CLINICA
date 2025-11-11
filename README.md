# Clinica Project

Aplicação de cadastro de pacientes, triagem e fila de espera usando **.NET Core 8 + EF Core (SQLite)** no backend e **Angular 18 + Bootstrap 5** no frontend.

## Estrutura do projeto

```
clinica_complete_project/
│
├── ClinicaBackend/        # Backend .NET Core
├── clinica-frontend/      # Frontend Angular
└── README.md
```

## Backend (ClinicaBackend)

### Requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQLite (não precisa instalar)

### Passos para rodar

```bash
cd ClinicaBackend
Start Without Debugging (Ctrl+f5)
dotnet run
```

O backend estará disponível em: https://localhost:7279

### Endpoints principais

- GET /api/paciente
- POST /api/paciente
- GET /api/triagem
- POST /api/triagem
- GET /api/filaEspera

## Frontend (clinica-frontend)

### Requisitos
- Node.js LTS
- Angular CLI

### Passos para rodar

```bash
cd clinica-frontend
ng serve --proxy-config proxy.conf.json
```

Frontend disponível em: http://localhost:4200

## Proxy config (proxy.conf.json)

```json
{
  "/api": {
    "target": "https://localhost:7279",
    "secure": false,
    "changeOrigin": true
  }
}
```

## Testando a aplicação

1. Abrir http://localhost:4200
2. Cadastro de Paciente
3. Triagem
4. Fila de Espera
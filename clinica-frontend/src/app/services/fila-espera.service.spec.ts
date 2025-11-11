import { TestBed } from '@angular/core/testing';

import { FilaEsperaService } from './fila-espera.service';

describe('FilaEsperaService', () => {
  let service: FilaEsperaService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(FilaEsperaService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});

import { Component } from '@angular/core';
import { UsuarioListComponent } from './components/usuario-list/usuario-list.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [UsuarioListComponent],
  template: `
    <div class="app">
      <app-usuario-list></app-usuario-list>
    </div>
  `,
  styles: [`
    .app {
      min-height: 100vh;
      background-color: #f8f9fa;
    }
  `]
})
export class AppComponent {
  title = 'PruebaSD.Web';
}
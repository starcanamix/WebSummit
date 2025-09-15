import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { PingService } from './services/ping.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('WebSummit');
  data = "tst";

   constructor(
    private readonly pingService: PingService
  ) {

    pingService.ping().subscribe(x=>{
      this.data = x.result;
    });

   }

  ping() {
    this.pingService.ping().subscribe(
      response => {
        console.log('Ping response:', response);
      },
      error => {
        console.log('Ping error:', error);
      }
    );
  }
}

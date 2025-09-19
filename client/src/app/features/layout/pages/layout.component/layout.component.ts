import { Component } from '@angular/core';
import { HeaderComponent } from '../../components/header.component/header.component';
import { FooterComponent} from '../../components/footer.component/footer.component';
import { RouterOutlet } from '@angular/router';
@Component({
  selector: 'app-layout.component',
  imports: [HeaderComponent, FooterComponent, RouterOutlet],
  templateUrl: './layout.component.html',
  styleUrl: './layout.component.css'
})
export class LayoutComponent {

}

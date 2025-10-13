import { Component } from '@angular/core';
import { SharedImportsModule } from '../../modules/sharedImports.module';

@Component({
    selector: 'app-loader',
    imports: [SharedImportsModule],
    templateUrl: './loader.component.html',
    styleUrl: './loader.component.scss',
})
export class LoaderComponent {}

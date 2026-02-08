import { Component, OnInit } from '@angular/core';
import { HeaderService } from '../header/header.service';

@Component({
  selector: 'app-nav',
  templateUrl: './nav.component.html',
  styleUrls: ['./nav.component.css']
})
export class NavComponent implements OnInit {

  isOpen: boolean = false;

  constructor(private headerService: HeaderService) { }

  ngOnInit(): void {
    this.headerService.isOpen.subscribe(isOpen => {
      this.isOpen = isOpen;
    });
  }

}

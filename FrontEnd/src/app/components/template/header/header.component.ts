import { Component, OnInit } from '@angular/core';
import { HeaderService } from './header.service';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css']
})
export class HeaderComponent implements OnInit {

  isSidebarOpen: boolean = true;

  constructor(private headerService: HeaderService) { }

  ngOnInit(): void {
    this.headerService.isOpen.subscribe(isOpen => {
      this.isSidebarOpen = isOpen;
    })
  }

  toggleSidebar(): void {
    this.headerService.toggle();
  }

}

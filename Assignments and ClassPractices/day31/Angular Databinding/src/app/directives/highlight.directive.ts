import { Directive, ElementRef, Input, OnInit } from '@angular/core';

@Directive({
  selector: '[appHighlight]',
  standalone: true
})
export class HighlightDirective implements OnInit {
  @Input() appHighlight!: number;

  constructor(private el: ElementRef) {}

  ngOnInit() {
    if (this.appHighlight > 2000) {
      this.el.nativeElement.style.backgroundColor = 'lightgoldenrodyellow';
    }
  }
}

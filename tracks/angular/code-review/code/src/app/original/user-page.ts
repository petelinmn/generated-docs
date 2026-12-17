import { ChangeDetectionStrategy, Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { User, UserApi } from '../shared/contracts';

@Component({
  selector: 'app-user-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<h1>{{ user?.name ?? 'Loading…' }}</h1>`,
})
export class UserPage implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly api = inject(UserApi);
  user?: User;

  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.api.get(id).subscribe((user) => (this.user = user));
  }
}

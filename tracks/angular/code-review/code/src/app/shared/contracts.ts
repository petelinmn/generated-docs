import { Observable } from 'rxjs';

// Types that the changed components use; they are not part of any pull request.
export interface User {
  id: number;
  name: string;
}

export abstract class UserApi {
  abstract get(id: number): Observable<User>;
}

export interface Message {
  id: number;
  text: string;
  read: boolean;
}

export abstract class MessageService {
  abstract load(): Observable<Message[]>;
}

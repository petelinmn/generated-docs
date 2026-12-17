import { cleanup } from '@testing-library/react';
import { afterEach } from 'vitest';

// vitest does not expose globals, so the DOM is cleaned up by hand
afterEach(cleanup);

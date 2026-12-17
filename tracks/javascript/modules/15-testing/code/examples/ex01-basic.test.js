/**
 * Example: a first test file on node:test with describe/it, hooks and error assertions.
 *
 * Module: javascript/15-testing (basics)
 * Run: node --test "examples/*.test.js"
 */
import { describe, it, beforeEach } from 'node:test';
import assert from 'node:assert/strict';
import { slugify } from './lib/util.js';

describe('slugify', () => {
  it('lowercases and joins words', () => { assert.equal(slugify('  Hello Big World '), 'hello-big-world'); });
  it('throws for non-strings', () => { assert.throws(() => slugify(null), TypeError); });
});

describe('beforeEach resets state', () => {
  let items;
  beforeEach(() => { items = []; });
  it('first test mutates', () => { items.push(1); assert.deepEqual(items, [1]); });
  it('second test sees a fresh array', () => { assert.deepEqual(items, []); });
});

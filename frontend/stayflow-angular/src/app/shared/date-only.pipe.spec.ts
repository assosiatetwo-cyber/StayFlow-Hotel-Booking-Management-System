import { describe, expect, it } from 'vitest';
import { DateOnlyPipe } from './date-only.pipe';

describe('DateOnlyPipe', () => {
  const pipe = new DateOnlyPipe();

  it('formats calendar dates without shifting them across time zones', () => {
    expect(pipe.transform('2026-12-19', 'long')).toBe('Saturday, Dec 19, 2026');
    expect(pipe.transform('2026-12-01', 'month')).toBe('December 2026');
  });

  it('returns malformed values unchanged', () => {
    expect(pipe.transform('not-a-date')).toBe('not-a-date');
  });
});

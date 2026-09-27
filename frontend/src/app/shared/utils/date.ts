/**
 * Calendário civil da projeção (`DataReferenciaProjecao` → America/Sao_Paulo).
 * Não usar `Date#toISOString()` para datas de formulário (pode mudar o dia em UTC).
 */
export const PROJECTION_TIME_ZONE = 'America/Sao_Paulo';

export function formatDateOnly(
  date: Date = new Date(),
  timeZone: string = PROJECTION_TIME_ZONE
): string {
  return new Intl.DateTimeFormat('en-CA', {
    timeZone,
    year: 'numeric',
    month: '2-digit',
    day: '2-digit'
  }).format(date);
}

export function hojeReferenciaProjecao(): string {
  return formatDateOnly(new Date());
}

/** Soma meses no calendário civil (sem conversão UTC); dia limitado ao fim do mês. */
export function addCalendarMonths(dateOnly: string, months: number): string {
  const parts = dateOnly.split('-').map(Number);
  const year = parts[0];
  const month = parts[1];
  const day = parts[2];
  if (!year || !month || !day) {
    return dateOnly;
  }

  const totalMonths = year * 12 + (month - 1) + months;
  const targetYear = Math.floor(totalMonths / 12);
  const targetMonth = (totalMonths % 12) + 1;
  const daysInMonth = daysInCalendarMonth(targetYear, targetMonth);
  const targetDay = Math.min(day, daysInMonth);

  return `${targetYear}-${pad2(targetMonth)}-${pad2(targetDay)}`;
}

export function mesReferenciaProjecao(date: Date = new Date()): string {
  return formatDateOnly(date).slice(0, 7);
}

function daysInCalendarMonth(year: number, month: number): number {
  return new Date(Date.UTC(year, month, 0)).getUTCDate();
}

function pad2(value: number): string {
  return String(value).padStart(2, '0');
}

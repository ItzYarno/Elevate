// Utility functions for enum labels

export const getAngelTypeLabel = (type?: AngelType): string => {
  if (type === undefined) return 'Onbekend';
  switch (type) {
    case 0: return 'Slab';
    case 1: return 'Verticaal';
    case 2: return 'Overhang';
    case 3: return 'Roof';
    default: return 'Onbekend';
  }
};

export const getTechnicalStyleLabel = (style?: TechnicalStyle): string => {
  if (style === undefined) return 'Onbekend';
  switch (style) {
    case 0: return 'Technisch';
    case 1: return 'Kracht';
    case 2: return 'Uithoudingvermogen';
    default: return 'Onbekend';
  }
};

export const getMovementTypeLabel = (type?: MovementType): string => {
  if (type === undefined) return 'Onbekend';
  switch (type) {
    case 0: return 'Balans';
    case 1: return 'Crimpy';
    case 2: return 'Sloper';
    default: return 'Onbekend';
  }
};

export const getClimbVariantLabel = (variant?: ClimbVariant): string => {
  if (variant === undefined) return 'Onbekend';
  switch (variant) {
    case 0: return 'Bouldering';
    case 1: return 'Lead Climbing';
    case 2: return 'Rope Climbing';
    default: return 'Onbekend';
  }
};

export const getResultsLabel = (results?: number): string => {
  if (results === undefined) return 'Onbekend';
  switch (results) {
    case 0: return 'Fail';
    case 1: return 'Finished';
    case 2: return 'Progress';
    case 3: return 'Flash';
    case 4: return 'OnSight';
    default: return 'Onbekend';
  }
};

export const getResultsColor = (results?: number): string => {
  if (results === undefined) return '#6b7280';
  switch (results) {
    case 0: return '#ef4444'; // Fail - red
    case 1: return '#22c55e'; // Finished - green
    case 2: return '#3b82f6'; // Progress - blue
    case 3: return '#f59e0b'; // Flash - orange
    case 4: return '#a855f7'; // OnSight - purple
    default: return '#6b7280';
  }
};

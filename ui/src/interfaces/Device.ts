export interface Device {
  id?: number;
  hostname: string;
  ip?: string;
  is_serial: boolean;
  description: string;
  specification: string;
  idDeviceType: number;
  idOs: number;
}

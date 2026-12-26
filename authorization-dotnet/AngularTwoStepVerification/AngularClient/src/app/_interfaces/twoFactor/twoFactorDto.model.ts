export interface TwoFactorDto {
  email: string;
  provider: string;
  token: string;
  loginToken: string;
}

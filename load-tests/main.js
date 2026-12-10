import http from 'k6/http';
import { sleep } from 'k6';

export default function () {
  http.get(`${__ENV.WEBAPI_B.HTTP}/foo`);
  sleep(1);
}
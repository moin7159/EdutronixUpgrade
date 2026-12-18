import http from 'k6/http';
import { check } from 'k6';

export const options = {
  vus: 1000,
  duration: '30s',
  hosts: {
    'api.edutronix.in': '192.168.1.50',
  },
};

export default function () {
  const res = http.get('https://api.edutronix.in/api/Datalist/StateList');

  if (res.status !== 200 && Math.random() < 0.01) {
    console.log('FAIL status=' + res.status + ' body=' + String(res.body).slice(0, 200));
  }

  check(res, {
    'status 200 hai': (r) => r.status === 200,
  });
}
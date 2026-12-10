
import http from 'k6/http';
import { check, sleep } from 'k6';
import { Counter, Rate } from 'k6/metrics';

// Custom metrics
const successfulRequests = new Counter('successful_requests');
const failedRequests = new Counter('failed_requests');
const errorRate = new Rate('error_rate');

// Environment configuration
const SCENARIO = __ENV.SCENARIO || 'single-cluster';
const THINK_TIME = Number(__ENV.THINK_TIME || 0);

export const options = {
  thresholds: {
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<500'],
    error_rate: ['rate<0.01'],
  },

  summaryTrendStats: [
    'avg',
    'min',
    'med',
    'max',
    'p(90)',
    'p(95)',
    'p(99)',
  ],
};

export default function () {
  const response = http.get(`${__ENV.WEBAPI_A_HTTP}/foo`, {
    tags: {
      endpoint: 'foo',
      scenario: SCENARIO,
    },
  });

  const success = check(response, {
    'status is 200': (r) => r.status === 200,
  });

  if (success) {
    successfulRequests.add(1);
  } else {
    failedRequests.add(1);
  }

  errorRate.add(!success);

  if (THINK_TIME > 0) {
    sleep(THINK_TIME);
  }
}

export function handleSummary(data) {
  return {
    stdout: textSummary(data),
    'summary.json': JSON.stringify(data, null, 2),
  };
}

function textSummary(data) {
  const metrics = data.metrics;

  const getValue = (metric, key) =>
    metrics[metric]?.values?.[key] ?? 'N/A';

  return `
Latency Playground - ${SCENARIO}

HTTP Request Duration:
  Average: ${getValue('http_req_duration', 'avg')} ms
  p50:     ${getValue('http_req_duration', 'med')} ms
  p95:     ${getValue('http_req_duration', 'p(95)')} ms
  p99:     ${getValue('http_req_duration', 'p(99)')} ms

HTTP Requests:
  Total:   ${getValue('http_reqs', 'count')}
  Failed:  ${getValue('http_req_failed', 'rate')}

Custom Metrics:
  Successful: ${getValue('successful_requests', 'count')}
  Failed:     ${getValue('failed_requests', 'count')}
  Error Rate: ${getValue('error_rate', 'rate')}
`;
}

import exec from 'k6/execution';
import http from 'k6/http';
import { check } from 'k6';

export const options = {
    scenarios: {
        stress_test: {
            executor: 'ramping-vus',
            startVUS: 0,
            stages: [
                { duration: '5s', target: __ENV.VUS ? parseInt(__ENV.VUS) : 100 },
                { duration: '15s', target: __ENV.VUS ? parseInt(__ENV.VUS) : 100 },
                { duration: '5s', target: 0 },
            ],
        },
    },
};

const TARGET_HANDLERS = {
    memory: (baseUrl) => {
        const res = http.get(`${baseUrl}/api/memory/items`);
        check(res, { 'status is 200': (r) => r.status === 200 });
    },
    memory_fast: (baseUrl) => {
        const res = http.get(`${baseUrl}/api/memory/items/fast`);
        check(res, { 'status is 200': (r) => r.status === 200 });
    },
    db_read: (baseUrl) => {
        const res = http.get(`${baseUrl}/api/database/items`);
        check(res, { 'status is 200': (r) => r.status === 200 });
    },
    db_write: (baseUrl) => {
        const randomSuffix = Math.random().toString(36).substring(7);
        const payload = JSON.stringify({ Name: `TestItem_${randomSuffix}`, Price: 10.00 });
        const params = { headers: { 'Content-Type': 'application/json' } };
        const res = http.post(`${baseUrl}/api/database/items`, payload, params);
        check(res, { 'status is 201': (r) => r.status === 201 });
    },
};

export default function () {
    const baseUrl = __ENV.API_URL || 'http://localhost:5034';
    const targetKey = __ENV.TARGET || 'memory';
    const handler = TARGET_HANDLERS[targetKey];

    if (!handler) {
        exec.test.abort(`Unexpected target: "${targetKey}". Aborting test.`)
        throw new Error(`Unexpected target: "${targetKey}". Available targets: ${Object.keys(TARGET_HANDLERS).join(', ')}`);
    }

    handler(baseUrl);
}
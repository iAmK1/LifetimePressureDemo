# Lifetime Pressure Demo

Demo code for **[How Memory Pressure Turns Into Performance Problems](https://youtu.be/VMz1AKU1z9c)** in [this short series](https://www.youtube.com/playlist?list=PLiXpBpTERQYuxhP79FUeMUF7SzfnkNYao) on YouTube.

This project demonstrates an important .NET performance idea:

> Allocation creates memory pressure.  
> Survival determines how expensive that pressure becomes.

The demo compares two API endpoints that do similar work but differ in **what stays alive across an `await`**.

- **Baseline**: copies out only the small data needed before the async boundary
- **Retained**: keeps using the larger `order` graph after the async boundary

Under load and with a constrained heap, that lifetime difference changes runtime behavior in ways that show up in memory usage, GC behavior, and request performance.

---

## What this demo shows

Both endpoints perform the same general business operation:

- load an order graph
- perform an async fraud-check style call
- return a result

The key difference is object lifetime.

### Baseline

The baseline version extracts only the small data it needs before `await`.  
That gives the larger object graph an opportunity to become unreachable earlier.

### Retained

The retained version still uses the full `order` object after `await`.  
That means the async state machine preserves access to that graph across suspension.

This is not necessarily a leak.  
It is **retention**.

Under heavy concurrency, retained objects can survive longer, increase the live set, and force the GC to work over more memory.

---

## Endpoints

- `/baseline/{id}`
- `/retained/{id}`

Example:

- `http://localhost:1946/baseline/1`
- `http://localhost:1946/retained/1`

---

## Requirements

- .NET 8 SDK or later
- Visual Studio
- [Bombardier](https://github.com/codesenberg/bombardier)

---

## How to run

### 1. Clone the repository

```bash
git clone <your-repo-url>
cd LifetimePressureDemo
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Run the app in Release mode with limited memory
In PowerShell:

```powershell
$env:DOTNET_GCHeapHardLimit="40000000"
dotnet run -c Release
```

This sets a GC heap hard limit (1GB) to make retention effects easier to observe under load.

---

## Profiling setup
For this demo, runtime behavior was observed using Visual Studio Performance Profiler.

### Profiler steps
1. Start the app with limited memory:
```powershell
$env:DOTNET_GCHeapHardLimit="40000000"
dotnet run -c Release
```
2. Warm up the endpoint you want to test.
3. In Visual Studio, attach Performance Profiler to the running process.
4. Enable the .NET Counters option.
5. Run the measured test.
6. Stop the process before switching to the other endpoint.

Typical counters to observe include:

* GC Heap Size
* GC Committed Bytes
* Working Set
* Allocation Rate
* GC Fragmentation
* Gen 0 / Gen 1 / Gen 2 size
* Gen 0 / Gen 1 / Gen 2 collection counts
* CPU usage

The goal is to compare the overall runtime pattern between the baseline and retained versions under the same memory constraint and load shape.

---

## Test procedure
The two endpoints were tested separately, using the following flow:

1. Run the app with limited memory
2. Warm up the baseline endpoint
3. Attach the performance profiler to the process
4. Run the measured test for the baseline endpoint
5. Stop the process
6. Run the app again with limited memory
7. Warm up the retained endpoint
8. Attach the performance profiler to the process
9. Run the measured test for the retained endpoint

---

## Baseline run
### 1. Start the app
```powershell
$env:DOTNET_GCHeapHardLimit="40000000"
dotnet run -c Release
````

### 2. Warm up the baseline endpoint
```powershell
bombardier -c 10 -d 10s http://localhost:1946/baseline/1
```
### 3. Attach Performance Profiler
In Visual Studio:

* Attach to the running process
* Start Performance Profiler
* Enable .NET Counters

### 4. Measured run for baseline
```powershell
bombardier -c 1000 -d 20s http://localhost:1946/baseline/1
```
### 5. Stop the app
Stop the running process before starting the retained test.

--- 

## Retained run
### 6. Start the app again with limited memory

```powershell
$env:DOTNET_GCHeapHardLimit="40000000"
dotnet run -c Release
```

###	7. Warm up the retained endpoint
```powershell
bombardier -c 10 -d 10s http://localhost:1946/retained/1
```
### 8. Attach Performance Profiler
In Visual Studio:

* Attach to the running process
* Start Performance Profiler
* Enable .NET Counters

### 9. Measured run for retained
```powershell
bombardier -c 1000 -d 20s http://localhost:1946/retained/1
```

---

## Why the process is restarted between runs
The process is intentionally stopped after the measured baseline run and started again before the retained run.

That gives each endpoint its own run under the same memory limit, instead of letting the second test inherit runtime state from the first one.

This makes the comparison easier to explain and easier to observe in the profiler.

---

## What to look for
Under the same heap limit and similar load conditions, the retained version should show a different runtime pattern:

* larger heap growth
* more memory staying live
* more pressure in older generations
* more expensive GC behavior
* lower throughput
* higher latency

The important idea is not just that memory gets allocated.
The important idea is that memory survives long enough to matter.

---

## Expected takeaway
This demo is built to show the difference between these two ideas:

* allocation
* retention

A lot of code allocates.
That alone does not always become a major performance problem.

What becomes expensive is when object graphs survive across async boundaries, overlap with other work, and increase the amount of live memory the runtime must carry forward.

In short:

**Same API. Different lifetime.**

and

**Allocation creates memory pressure. But survival determines how expensive that pressure becomes.**

## Notes
* This is a teaching demo, not a production application
* Exact numbers will vary by machine and environment
* The important result is the directional difference between baseline and retained under the same test setup
* For this demo, runtime behavior was observed through **Visual Studio Performance Profiler + .NET Counters**
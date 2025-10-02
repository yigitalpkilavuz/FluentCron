using BenchmarkDotNet.Running;
using FluentCron.Benchmarks;

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);


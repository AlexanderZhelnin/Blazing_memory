// -----------------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
// -----------------------------------------------------------------------

using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;
using System.Collections;

namespace BenchmarkMemory
{
    internal class Program
    {
        static void Main(string[] args)
        {
          
            var _ = BenchmarkRunner.Run(typeof(Program).Assembly);
        }
    }
}

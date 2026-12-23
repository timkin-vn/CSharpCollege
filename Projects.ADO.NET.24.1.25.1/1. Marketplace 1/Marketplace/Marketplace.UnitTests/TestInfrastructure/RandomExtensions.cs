using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.UnitTests.TestInfrastructure
{
    public static class RandomExtensions
    {
        public static decimal NextDecimal(this Random random) => new decimal(
            lo: random.Next(),
            mid: random.Next(),
            hi: random.Next(0x204FCE5E),
            isNegative: false,
            scale: 28
            );

        public static decimal NextDecimal(this Random random, decimal min, decimal max)
        {
            if(max < min) throw new ArgumentOutOfRangeException(nameof(min), "min must be less than or equal to max.");
            return min + random.NextDecimal() * (max - min);
        }
    }
}

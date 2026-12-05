using System;

namespace HoKHub.Models
{
    [Flags]
    public enum HeroRole
    {
        None = 0,
        Tank = 1,
        Fighter = 2,
        Assassin = 4,
        Mage = 8,
        Marksman = 16,
        Support = 32
    }
    public class Hero
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public HeroRole Roles { get; set; }
        public string ImageFile { get; set; } = string.Empty;
        public string SplashFile { get; set; } = string.Empty;
    }
}
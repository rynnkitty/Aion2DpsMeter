using System;

namespace Aion2DpsMeter.Models
{
    public class ParsedDamagePacket : IComparable<ParsedDamagePacket>
    {
        private int _actorId;
        private int _targetId;
        private int _flag;
        private int _damage;
        private int _skillCode;
        private int _type;
        private int _unknown;
        private int _switchVariable;
        private int _loop;
        private readonly long _timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        private readonly Guid _uuid = Guid.NewGuid();
        private SpecialDamage _specials = SpecialDamage.None;
        private bool _dot;

        public void SetSpecials(SpecialDamage specials) { _specials = specials; }
        public void SetActorId(int value)       { _actorId = value; }
        public void SetTargetId(int value)      { _targetId = value; }
        public void SetFlag(int value)          { _flag = value; }
        public void SetDamage(int value)        { _damage = value; }
        public void SetSkillCode(int value)     { _skillCode = value; }
        public void SetUnknown(int value)       { _unknown = value; }
        public void SetSwitchVariable(int value){ _switchVariable = value; }
        public void SetLoop(int value)          { _loop = value; }
        public void SetType(int value)          { _type = value; }
        public void SetDot(bool value)          { _dot = value; }

        public int GetActorId()         => _actorId;
        public int GetTargetId()        => _targetId;
        public int GetFlag()            => _flag;
        public int GetDamage()          => _damage;
        public int GetSkillCode()       => _skillCode;
        public int GetUnknown()         => _unknown;
        public int GetSwitchVariable()  => _switchVariable;
        public int GetLoop()            => _loop;
        public int GetType()            => _type;
        public long GetTimestamp()      => _timestamp;
        public Guid GetUuid()           => _uuid;
        public SpecialDamage GetSpecials() => _specials;

        public bool IsCrit()  => _type == 3;
        public bool IsDoT()   => _dot;

        public int CompareTo(ParsedDamagePacket other)
        {
            if (other == null) return 1;
            int c = _timestamp.CompareTo(other._timestamp);
            return c != 0 ? c : _uuid.CompareTo(other._uuid);
        }
    }
}

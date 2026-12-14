using System.Collections.Generic;
using Game.Core.Common.Entities;
using Game.Core.Common.Enums;

namespace Game.Core.Services
{
    // Lưu class nhân vật đã chọn và bộ đệm bản ghi DB (nếu đã đồng bộ từ Backend) xuyên suốt các scene.
    public sealed class CharacterSelectionSession
    {
        private readonly Dictionary<CharacterClass, CharacterRecord> _dbRecordsByClass =
            new Dictionary<CharacterClass, CharacterRecord>();

        public static CharacterSelectionSession Instance { get; } = new CharacterSelectionSession();

        public CharacterClass SelectedClass { get; private set; } = CharacterClass.Warrior;
        public bool HasSelection { get; private set; }

        // Ghi nhận class nhân vật được chọn.
        public void SelectClass(CharacterClass characterClass)
        {
            SelectedClass = characterClass;
            HasSelection = true;
        }

        // Lưu bản ghi chỉ số gốc của class đã đồng bộ từ bảng characters (Database - ưu tiên số 1).
        public void SetDatabaseRecord(CharacterClass characterClass, CharacterRecord record)
        {
            if (record == null)
            {
                _dbRecordsByClass.Remove(characterClass);
                return;
            }

            _dbRecordsByClass[characterClass] = record;
        }

        // Lấy bản ghi chỉ số từ Database nếu đã đồng bộ.
        public CharacterRecord GetDatabaseRecord(CharacterClass characterClass)
        {
            return _dbRecordsByClass.TryGetValue(characterClass, out CharacterRecord record)
                ? record
                : null;
        }

        // Đặt lại lựa chọn và xóa bộ đệm phiên.
        public void Clear()
        {
            SelectedClass = CharacterClass.Warrior;
            HasSelection = false;
            _dbRecordsByClass.Clear();
        }
    }
}

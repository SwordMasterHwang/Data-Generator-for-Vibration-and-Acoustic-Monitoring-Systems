// -----------------------------------------------------------------------------
// Generic Binary Reader Function
//
// 이 코드는 제가 직접 개발한 기능을 바탕으로, 보안상 실제 업무 코드를 그대로 공개하지 않고
// 포트폴리오 용도로 일부 수정·단순화하여 작성한 버전입니다.
// 목적은 "개인 포트폴리오"이며, 외부 연구/학습/데모를 위한 예제 코드 제공이 아닙니다.
//
// 기능 요약:
// - 바이너리 파일을 읽어 더미 헤더와 채널 데이터를 파싱합니다.
// - 예약 영역(reserved)을 포함해 다양한 구조를 흉내내며, 실제 업무 포맷과는 다릅니다.
// - 포트폴리오용으로 배열 크기와 필드 구성을 단순화했습니다.
//
// 주의사항:
// - 본 코드는 공개용 데모로, 실제 장비/업체의 포맷을 반영하지 않습니다.
// - 필요 시 추가적인 예약 바이트나 더미 필드를 삽입하여 구조 추정을 더 어렵게 만들 수 있습니다.
// - 구조와 변수명은 공개용으로 임의 설정된 것입니다.
// -----------------------------------------------------------------------------

public class GenericBinaryReader
{
    // 더미 헤더  
    char[] headerTag;
    ushort deviceId, mainIndex, totalCount;
    char[] logTimestamp;

    uint sampleRate;
    ushort recordId, passCount;

    uint recordDuration;
    ushort categoryType;

    // 더미 주파수
    float bandA_Low, bandA_High;
    float bandB_Low, bandB_High;

    // 더미 임계치
    float thA_Low, thA_High;
    float thB_Low, thB_High;

    // 더미 알람
    ushort alarmCode;
    ushort minLevel;
    uint storageAlert;

    // 더미 파라미터
    ushort compFlag;
    float compValue;
    float rangeLow, rangeHigh;
    float rangeExtraLow, rangeExtraHigh;

    ushort analysis1, analysis2, analysis3, analysis4;

    // 더미 배열
    ushort[] channelIds = new ushort[5];
    ushort[] alarmPerChannel = new ushort[5];
    ushort[] aegischannel = new ushort[5];
    ushort[] targetalarm = new ushort[5];
    float[] aegisOffset = new float[5];
    float[] aegisBandA = new float[5];
    float[] aegisBandB = new float[5];

    float[,] avgData = new float[5, 100];
    float[,] enemyData = new float[5, 100];
    float[,] phaseData = new float[5, 100];
    float[,] chData = new float[5, 100];

    float[] pairValA = new float[5];
    float[] pairValB = new float[5];

    List<int> pairIndex = new List<int>();

    ushort[] subIds = new ushort[2];
    char[,] subNames = new char[2, 8];

    public void ReadBinary(string file)
    {
        try
        {
            using var fs = new FileStream(file, FileMode.Open, FileAccess.Read);
            using var br = new BinaryReader(fs);

            // --- Header ---
            headerTag = br.ReadChars(10);
            deviceId = br.ReadUInt16();
            mainIndex = br.ReadUInt16();
            totalCount = br.ReadUInt16();
            br.ReadBytes(8); // reserved

            logTimestamp = br.ReadChars(20);
            br.ReadBytes(8); // reserved

            sampleRate = br.ReadUInt32();
            recordId = br.ReadUInt16();
            passCount = br.ReadUInt16();

            recordDuration = br.ReadUInt32();
            categoryType = br.ReadUInt16();
            br.ReadBytes(8); // reserved
            br.ReadBytes(8); // reserved

            // 주파수
            bandA_Low = br.ReadSingle();
            bandA_High = br.ReadSingle();
            bandB_Low = br.ReadSingle();
            bandB_High = br.ReadSingle();
            br.ReadBytes(8); // reserved
            br.ReadBytes(8); // reserved

            // 임계치
            thA_Low = br.ReadSingle();
            thA_High = br.ReadSingle();
            thB_Low = br.ReadSingle();
            thB_High = br.ReadSingle();
            br.ReadBytes(8); // reserved
            br.ReadBytes(8); // reserved

            // 알람/스토리지
            alarmCode = br.ReadUInt16();
            minLevel = br.ReadUInt16();
            storageAlert = br.ReadUInt32();

            // 파라미터
            compFlag = br.ReadUInt16();
            br.ReadBytes(8); // reserved
            br.ReadBytes(8); // reserved
            compValue = br.ReadSingle();

            rangeLow = br.ReadSingle();
            rangeHigh = br.ReadSingle();
            rangeExtraLow = br.ReadSingle();  
            rangeExtraHigh = br.ReadSingle();
            br.ReadBytes(16); // reserved

            analysis1 = br.ReadUInt16();
            analysis2 = br.ReadUInt16();
            analysis3 = br.ReadUInt16();
            analysis4 = br.ReadUInt16();
            br.ReadBytes(8); // reserved

            // --- 더미 데이터 ---
            var sampleCount = checked((int)(recordDuration * sampleRate);
            var rawData = new float[5, sampleCount];
            var chanNames = new char[5, 8];

            for (int i = 0; i < 5; i++)
            {
                channelIds[i] = br.ReadUInt16();
                alarmPerChannel[i] = br.ReadUInt16();
                br.ReadBytes(8); // reserved

                for (int n = 0; n < 8; n++)
                    chanNames[i, n] = br.ReadChar();

                aegischannel[i] = br.ReadUInt16();
                targetalarm[i] = br.ReadUInt16();
                aegisOffset[i] = br.ReadSingle();

                aegisBandA[i] = br.ReadSingle();
                aegisBandB[i] = br.ReadSingle();

                br.ReadBytes(24); // reserved

                for (int j = 0; j < sampleCount; j++)
                    rawData[i, j] = br.ReadSingle();
            }

            for (int j = 0; j < 5; j++)
                for (int k = 0; k < 100; k++)
                    avgData[j, k] = br.ReadSingle();

            for (int j = 0; j < 5; j++) pairIndex.Add(j);
            pairIndex.RemoveAt(0);

            while (pairIndex.Count > 0)
            {
                for (int i = 0; i < pairIndex.Count; i++)
                {
                    for (int j = 0; j < 100; j++)
                        enemyData[i, j] = br.ReadSingle();
                    for (int j = 0; j < 100; j++)
                        phaseData[i, j] = br.ReadSingle();
                    for (int j = 0; j < 100; j++)
                        chData[i, j] = br.ReadSingle();

                    pairValA[i] = br.ReadSingle();
                    pairValB[i] = br.ReadSingle();
                    br.ReadBytes(8); // reserved
                }
                pairIndex.RemoveAt(0);
            }

            var subRaw = new float[2, sampleCount];

            for (int j = 0; j < 2; j++)
            {
                subIds[j] = br.ReadUInt16();
                br.ReadBytes(8); // reserved

                for (int n = 0; n < 8; n++)
                    subNames[j, n] = br.ReadChar();

                for (int k = 0; k < sampleCount; k++)
                    subRaw[j, k] = br.ReadSingle();
            }

            ProcessData(rawData, chanNames, subRaw);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Parsing failed: {ex.GetType().Name} - {ex.Message}");
        }
    }

}





// -----------------------------------------------------------------------------
// Generic Binary Writer Function
//
// 이 코드는 제가 직접 개발한 기능을 바탕으로, 보안상 실제 업무 코드를 그대로 공개하지 않고
// 포트폴리오 용도로 일부 수정·단순화하여 작성한 버전입니다.
// 목적은 "개인 포트폴리오"이며, 외부 연구/학습/데모를 위한 예제 코드 제공이 아닙니다.
//
// 기능 요약:
// - BinaryWriter를 사용하여 더미 헤더와 채널/평균/페어/서브 블록을 순서대로 기록합니다.
// - 배열 크기와 필드 구성은 공개용으로 임의 조정되어 있으며 실제 포맷과 다릅니다.
//   (채널 5개, 채널명 8글자, 스펙트럼 100포인트, 서브 블록 2개)
// - 신호 합성(1~5차 기본 + 6~10차 옵션)과 화이트 노이즈를 합산하여 Raw 데이터를 기록합니다.
// - 구조 식별을 어렵게 하기 위해 중간중간 예약 바이트(reserved)를 삽입합니다.
// - 포트폴리오용으로 배열 크기와 필드 구성을 단순화했습니다.
//
// 주의사항:
// - 본 코드는 공개용 데모로, 실제 장비/업체의 포맷을 반영하지 않습니다.
// - 필요 시 추가적인 예약 바이트나 더미 필드를 삽입하여 구조 추정을 더 어렵게 만들 수 있습니다.
// - 구조와 변수명은 공개용으로 임의 설정된 것입니다.
// -----------------------------------------------------------------------------
public class GenericBinaryWriter
{
    string filename = null;
    string filepath = null;

    float normalrate;

    Random random = new Random();

     try
        {
            normalrate = Convert.ToSingle(normalratetextBox.Text);
        }
     catch (Exception ex)
        {
            normalrate = 10f;
        }

    //Defualt Value
    //1차 모드 min ~ max
    minValue_first = first_frequency* (1 - normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%
    maxValue_frist = first_frequency* (1 + normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%
    //2차 모드 min ~ max
    minValue_second = second_frequency* (1 - normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%
    maxValue_second = second_frequency* (1 + normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%
    //3차 모드 min ~ max
    minValue_third = third_frequency* (1 - normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%
    maxValue_third = third_frequency* (1 + normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%
    //4차 모드 min ~ max
    minValue_fourth = fourth_frequency* (1 - normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%
    maxValue_fourth = fourth_frequency* (1 + normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%   
    //5차 모드 min ~ max
    minValue_fifth = fifth_frequency* (1 - normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%
    maxValue_fifth = fifth_frequency* (1 + normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%   

    //Option Value  6 ~ 10 차 모드 라디오 버튼 선택에 따라 
    //6차 모드 min ~ max
    minValue_sixth = sixth_frequency* (1 - normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%
    maxValue_sixth = sixth_frequency* (1 + normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%
    //7차 모드 min ~ max
    minValue_seventh = seventh_frequency* (1 - normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%
    maxValue_seventh = seventh_frequency* (1 + normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%
    //8차 모드 min ~ max
    minValue_eighth = eighth_frequency* (1 - normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%
    maxValue_eighth = eighth_frequency* (1 + normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%
    //9차 모드 min ~ max
    minValue_ninth = ninth_frequency* (1 - normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%
    maxValue_ninth = ninth_frequency* (1 + normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%   
    //10차 모드 min ~ max
    minValue_tenth = tenth_frequency* (1 - normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10%
    maxValue_tenth = tenth_frequency* (1 + normalrate* 0.01f); // 입력 값 * 0.01 ex) 10 * 0.01 = 0.1 = 10% 

    AddNoise();

    // 기본 1~5차 모드 오차
    random_first = Convert.ToSingle(random.NextDouble() * (maxValue_frist - minValue_first) + minValue_first);
    random_second = Convert.ToSingle(random.NextDouble() * (maxValue_second - minValue_second) + minValue_second);
    random_third = Convert.ToSingle(random.NextDouble() * (maxValue_third - minValue_third) + minValue_third);
    random_fourth = Convert.ToSingle(random.NextDouble() * (maxValue_fourth - minValue_fourth) + minValue_fourth);
    random_fifth = Convert.ToSingle(random.NextDouble() * (maxValue_fifth - minValue_fifth) + minValue_fifth);

    // 옵션 6~10차
    if (isSixth)
    {
        random_sixth = Convert.ToSingle(random.NextDouble() * (maxValue_sixth - minValue_sixth) + minValue_sixth);
    }
    else if (isSeventh)
    {
        random_sixth = Convert.ToSingle(random.NextDouble() * (maxValue_sixth - minValue_sixth) + minValue_sixth);
        random_seventh = Convert.ToSingle(random.NextDouble() * (maxValue_seventh - minValue_seventh) + minValue_seventh);
    }
    else if (isEighth)
    {
        random_sixth = Convert.ToSingle(random.NextDouble() * (maxValue_sixth - minValue_sixth) + minValue_sixth);
        random_seventh = Convert.ToSingle(random.NextDouble() * (maxValue_seventh - minValue_seventh) + minValue_seventh);
        random_eighth = Convert.ToSingle(random.NextDouble() * (maxValue_eighth - minValue_eighth) + minValue_eighth);
    }
    else if (isNinth)
    {
        random_sixth = Convert.ToSingle(random.NextDouble() * (maxValue_sixth - minValue_sixth) + minValue_sixth);
        random_seventh = Convert.ToSingle(random.NextDouble() * (maxValue_seventh - minValue_seventh) + minValue_seventh);
        random_eighth = Convert.ToSingle(random.NextDouble() * (maxValue_eighth - minValue_eighth) + minValue_eighth);
        random_ninth = Convert.ToSingle(random.NextDouble() * (maxValue_ninth - minValue_ninth) + minValue_ninth);
    }
    else if (isTenth)
    {
        random_sixth = Convert.ToSingle(random.NextDouble() * (maxValue_sixth - minValue_sixth) + minValue_sixth);
        random_seventh = Convert.ToSingle(random.NextDouble() * (maxValue_seventh - minValue_seventh) + minValue_seventh);
        random_eighth = Convert.ToSingle(random.NextDouble() * (maxValue_eighth - minValue_eighth) + minValue_eighth);
        random_ninth = Convert.ToSingle(random.NextDouble() * (maxValue_ninth - minValue_ninth) + minValue_ninth);
        random_tenth = Convert.ToSingle(random.NextDouble() * (maxValue_tenth - minValue_tenth) + minValue_tenth);
    }

    if (isSixth)
    {
        filename = "GEN_" + string.Format("{0:0.00}", random_first) + "_" + string.Format("{0:0.00}", random_second) + "_" + string.Format("{0:0.00}", random_third) + "_"
                         + string.Format("{0:0.00}", random_fourth) + "_" + string.Format("{0:0.00}", random_fifth) + "_" + string.Format("{0:0.00}", random_sixth) + "_DEMO.bin";
    }
    else if (isSeventh)
    {
        filename = "GEN_" + string.Format("{0:0.00}", random_first) + "_" + string.Format("{0:0.00}", random_second) + "_" + string.Format("{0:0.00}", random_third) + "_"
                         + string.Format("{0:0.00}", random_fourth) + "_" + string.Format("{0:0.00}", random_fifth) + "_" + string.Format("{0:0.00}", random_sixth) + "_"
                         + string.Format("{0:0.00}", random_seventh) + "_DEMO.bin";
    }
    else if (isEighth)
    {
        filename = "GEN_" + string.Format("{0:0.00}", random_first) + "_" + string.Format("{0:0.00}", random_second) + "_" + string.Format("{0:0.00}", random_third) + "_"
                         + string.Format("{0:0.00}", random_fourth) + "_" + string.Format("{0:0.00}", random_fifth) + "_" + string.Format("{0:0.00}", random_sixth) + "_"
                         + string.Format("{0:0.00}", random_seventh) + "_" + string.Format("{0:0.00}", random_eighth) + "_DEMO.bin";
    }
    else if (isNinth)
    {
        filename = "GEN_" + string.Format("{0:0.00}", random_first) + "_" + string.Format("{0:0.00}", random_second) + "_" + string.Format("{0:0.00}", random_third) + "_"
                         + string.Format("{0:0.00}", random_fourth) + "_" + string.Format("{0:0.00}", random_fifth) + "_" + string.Format("{0:0.00}", random_sixth) + "_"
                         + string.Format("{0:0.00}", random_seventh) + "_" + string.Format("{0:0.00}", random_eighth) + "_" + string.Format("{0:0.00}", random_ninth) + "_DEMO.bin";
    }
    else if (isTenth)
    {
        filename = "GEN_" + string.Format("{0:0.00}", random_first) + "_" + string.Format("{0:0.00}", random_second) + "_" + string.Format("{0:0.00}", random_third) + "_"
                         + string.Format("{0:0.00}", random_fourth) + "_" + string.Format("{0:0.00}", random_fifth) + "_" + string.Format("{0:0.00}", random_sixth) + "_"
                         + string.Format("{0:0.00}", random_seventh) + "_" + string.Format("{0:0.00}", random_eighth) + "_" + string.Format("{0:0.00}", random_ninth) + "_"
                         + string.Format("{0:0.00}", random_tenth) + "_DEMO.bin";
    }
    else
    {
        filename = "GEN_" + string.Format("{0:0.00}", random_first) + "_" + string.Format("{0:0.00}", random_second) + "_" + string.Format("{0:0.00}", random_third) + "_"
                         + string.Format("{0:0.00}", random_fourth) + "_" + string.Format("{0:0.00}", random_fifth) + "_DEMO.bin";
    }

    filepath = compsitePath + @"\" + filename; // 경로 지정

    if (File.Exists(filepath))
    {
        File.Delete(filepath);
    }

    using var fileStream = new FileStream(filepath, FileMode.CreateNew, FileAccess.Write);
    using var bw = new BinaryWriter(fileStream);

    byte[] bytes;

    try
    {
        // 헤더
        bw.Write(headerTag);                 // 10 chars
        bw.Write(deviceId);                  // ushort
        bw.Write(mainIndex);                 // ushort
        bw.Write(totalCount);                // ushort
        bytes = new byte[8]; bw.Write(bytes);// reserved 8

        bw.Write(logTimestamp);              // 20 chars
        bytes = new byte[8]; bw.Write(bytes);// reserved 8

        bw.Write(sampleRate);                // uint
        bw.Write(recordId);                  // ushort
        bw.Write(passCount);                 // ushort

        bw.Write(recordDuration);            // uint
        bw.Write(categoryType);              // ushort
        bytes = new byte[8]; bw.Write(bytes);// reserved 8
        bytes = new byte[8]; bw.Write(bytes);// reserved 8

        // 주파수
        bw.Write(bandA_Low); bw.Write(bandA_High);
        bw.Write(bandB_Low); bw.Write(bandB_High);
        bytes = new byte[8]; bw.Write(bytes);// reserved 8
        bytes = new byte[8]; bw.Write(bytes);// reserved 8

        // 임계치
        bw.Write(thA_Low); bw.Write(thA_High);
        bw.Write(thB_Low); bw.Write(thB_High);
        bytes = new byte[8]; bw.Write(bytes);// reserved 8
        bytes = new byte[8]; bw.Write(bytes);// reserved 8

        // 알람
        bw.Write(alarmCode);
        bw.Write(minLevel);
        bw.Write(storageAlert);

        // 파라미터
        bw.Write(compFlag);
        bytes = new byte[8]; bw.Write(bytes);// reserved 8
        bytes = new byte[8]; bw.Write(bytes);// reserved 8
        bw.Write(compValue);

        bw.Write(rangeLow);
        bw.Write(rangeHigh);
        bw.Write(rangeExtraLow);
        bw.Write(rangeExtraHigh);
        bytes = new byte[16]; bw.Write(bytes); // reserved 16

        bw.Write(analysis1);
        bw.Write(analysis2);
        bw.Write(analysis3);
        bw.Write(analysis4);
        bytes = new byte[8]; bw.Write(bytes); // reserved 8

        // 채널 데이터
        var sampleCount = checked((int)(recordDuration * sampleRate));
        float[,] rawData = new float[5, sampleCount];
        char[,] chanNames = new char[5, 8];

        for (int i = 0; i < 5; i++)
        {
            bw.Write(channelIds[i]);          // ushort
            bw.Write(alarmPerChannel[i]);     // ushort
            bytes = new byte[8]; bw.Write(bytes); // reserved 8

            for (int n = 0; n < 8; n++)
                bw.Write(chanNames[i, n]);    // 1 byte per char (BinaryWriter.Write(char))

            bw.Write(aegischannel[i]);        // ushort
            bw.Write(targetalarm[i]);         // ushort
            bw.Write(aegisOffset[i]);         // float

            bw.Write(aegisBandA[i]);          // float
            bw.Write(aegisBandB[i]);          // float

            bytes = new byte[24]; bw.Write(bytes); // reserved 24

            // Raw
            int idx = 0;
            for (int n = 0; n < 5; n++)
            {
                for (int j = 0; j < recordDuration; j++, idx++)
                {
                    // 1~5차 기본 모드
                    first_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_first - (pi * (phase / 180))) * (first_amplitude + offset));
                    second_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_second - (pi * (phase / 180))) * (second_amplitude + offset));
                    third_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_third - (pi * (phase / 180))) * (third_amplitude + offset));
                    fourth_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_fourth - (pi * (phase / 180))) * (fourth_amplitude + offset));
                    fifth_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_fifth - (pi * (phase / 180))) * (fifth_amplitude + offset));

                    // 옵션 6~10차
                    if (isSixth)
                    {
                        sixth_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_sixth - (pi * (phase / 180))) * (sixth_amplitude + offset));
                    }
                    else if (isSeventh)
                    {
                        sixth_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_sixth - (pi * (phase / 180))) * (sixth_amplitude + offset));
                        seventh_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_seventh - (pi * (phase / 180))) * (seventh_amplitude + offset));
                    }
                    else if (isEighth)
                    {
                        sixth_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_sixth - (pi * (phase / 180))) * (sixth_amplitude + offset));
                        seventh_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_seventh - (pi * (phase / 180))) * (seventh_amplitude + offset));
                        eighth_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_eighth - (pi * (phase / 180))) * (eighth_amplitude + offset));
                    }
                    else if (isNinth)
                    {
                        sixth_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_sixth - (pi * (phase / 180))) * (sixth_amplitude + offset));
                        seventh_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_seventh - (pi * (phase / 180))) * (seventh_amplitude + offset));
                        eighth_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_eighth - (pi * (phase / 180))) * (eighth_amplitude + offset));
                        ninth_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_ninth - (pi * (phase / 180))) * (ninth_amplitude + offset));
                    }
                    else if (isTenth)
                    {
                        sixth_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_sixth - (pi * (phase / 180))) * (sixth_amplitude + offset));
                        seventh_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_seventh - (pi * (phase / 180))) * (seventh_amplitude + offset));
                        eighth_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_eighth - (pi * (phase / 180))) * (eighth_amplitude + offset));
                        ninth_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_ninth - (pi * (phase / 180))) * (ninth_amplitude + offset));
                        tenth_data = Convert.ToSingle(Math.Sin(2 * pi * (time * (j + 1)) * random_tenth - (pi * (phase / 180))) * (tenth_amplitude + offset));
                    }

                    float sampleValue;
                    if (isTenth) sampleValue = first_data + second_data + third_data + fourth_data + fifth_data + sixth_data + seventh_data + eighth_data + ninth_data + tenth_data + whiteNoise[i, j];
                    else if (isNinth) sampleValue = first_data + second_data + third_data + fourth_data + fifth_data + sixth_data + seventh_data + eighth_data + ninth_data + whiteNoise[i, j];
                    else if (isEighth) sampleValue = first_data + second_data + third_data + fourth_data + fifth_data + sixth_data + seventh_data + eighth_data + whiteNoise[i, j];
                    else if (isSeventh) sampleValue = first_data + second_data + third_data + fourth_data + fifth_data + sixth_data + seventh_data + whiteNoise[i, j];
                    else if (isSixth) sampleValue = first_data + second_data + third_data + fourth_data + fifth_data + sixth_data + whiteNoise[i, j];
                    else sampleValue = first_data + second_data + third_data + fourth_data + fifth_data + whiteNoise[i, j];

                    rawData[i, idx] = sampleValue;
                    bw.Write(sampleValue); // float
                }
            }
        }

        // 평균 데이터(5 x 100)
        for (int j = 0; j < 5; j++)
            for (int k = 0; k < 100; k++)
                bw.Write(avgData[j, k]);

        // 페어 데이터
        List<int> pairIndexLocal = new List<int>();
        for (int j = 0; j < 5; j++) pairIndexLocal.Add(j);
        pairIndexLocal.RemoveAt(0);

        while (pairIndexLocal.Count > 0)
        {
            for (int i = 0; i < pairIndexLocal.Count; i++)
            {
                for (int j = 0; j < 100; j++) bw.Write(enemyData[i, j]); // float
                for (int j = 0; j < 100; j++) bw.Write(phaseData[i, j]); // float
                for (int j = 0; j < 100; j++) bw.Write(chData[i, j]);    // float

                bw.Write(pairValA[i]); // float
                bw.Write(pairValB[i]); // float
                bytes = new byte[8]; bw.Write(bytes); // reserved 8 
            }
            pairIndexLocal.RemoveAt(0);
        }

        // 서브 데이터
        float[,] subRaw = new float[2, sampleCount];
        for (int j = 0; j < 2; j++)
        {
            bw.Write(subIds[j]);              // ushort
            bytes = new byte[8]; bw.Write(bytes); // reserved 8

            for (int n = 0; n < 8; n++)
                bw.Write(subNames[j, n]);     // char

            for (int k = 0; k < sampleCount; k++)
                bw.Write(subRaw[j, k]);       // float
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }

    //WhiteNoise 추가 함수
    private void AddNoise()
    {
        const int channelCount = 5;                 // 채널: 5개
        int samplesPerBlock = checked((int)recordDuration);

        Random random = new Random();//Random 클래스
        const float amp = 0.0001f; // 범위: -0.0001 ~ +0.0001

        for (int i = 0; i < channelCount; i++)
            {
            for (int j = 0; j < samplesPerBlock; j++)//ivms 데이터 개수까지
            {
                whiteNoise[i, j] += Convert.ToSingle(random.NextDouble() * (amp * 2) - amp); // -0.001 ~ +0.001 난수 발생
            }
        }
    }
}

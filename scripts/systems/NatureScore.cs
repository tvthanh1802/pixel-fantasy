using Godot;
using System;
namespace PixelFantasy.Systems;

public static class NatureScore
{
    public static AudioStreamWav Create(bool night)
    {
        const int rate=22050, seconds=8;
        int length=rate*seconds;
        byte[] data=new byte[length*2];
        for(int i=0;i<length;i++)
        {
            double t=(double)i/rate;
            double local=t%(night?.5:2);
            double duration=night?.12:.30;
            double envelope=local<duration?Math.Sin(Math.PI*local/duration):0;
            double frequency=night?3900:1800+1200*local;
            var value=(short)(Math.Sin(2*Math.PI*frequency*local)*envelope*(night?480:1000));
            data[i*2]=(byte)value;data[i*2+1]=(byte)(value>>8);
        }
        return new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=rate,Data=data,LoopMode=AudioStreamWav.LoopModeEnum.Forward,LoopEnd=length};
    }
}

using Godot;
using System;
namespace PixelFantasy.Systems;
public enum StepMaterial { Grass, Dirt, Stone, Wood }
public static class FootstepScore
{
    public static StepMaterial Surface(bool mine,bool indoor,int atlasRow) =>
        mine?StepMaterial.Stone:indoor?StepMaterial.Wood:atlasRow==0?StepMaterial.Grass:atlasRow==1?StepMaterial.Dirt:StepMaterial.Stone;
    public static AudioStreamWav Create(StepMaterial material)
    {
        const int rate=22050;
        int length=rate/6;
        var data=new byte[length*2];var rng=new Random(71+(int)material);double filtered=0;
        double freq=material switch {StepMaterial.Grass=>110,StepMaterial.Dirt=>85,StepMaterial.Stone=>180,_=>240};
        for(int i=0;i<length;i++)
        {
            double t=(double)i/rate,noise=rng.NextDouble()*2-1;
            filtered=.65*filtered+.35*noise;
            double envelope=Math.Exp(-t*(material==StepMaterial.Grass?26:40))*Math.Min(1,t*500);
            double grit=material==StepMaterial.Grass?noise*.7:filtered*.5;
            short sample=(short)(Math.Clamp((grit+Math.Sin(2*Math.PI*freq*t)*.35)*envelope,-1,1)*6000);
            data[2*i]=(byte)sample;data[2*i+1]=(byte)(sample>>8);
        }
        return new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=rate,Data=data};
    }
}

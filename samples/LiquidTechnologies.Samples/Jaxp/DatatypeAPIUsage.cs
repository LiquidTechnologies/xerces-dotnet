/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 * 
 *      http://www.apache.org/licenses/LICENSE-2.0
 * 
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (jaxp/DatatypeAPIUsage.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Samples.Jaxp
{
    /// <summary>A sample which demonstrates usage of the JAXP 1.3 Datatype API.</summary>
    public class DatatypeAPIUsage
    {
        public static void Main(string[] args)
        {
            try {
                DatatypeFactory df = DatatypeFactory.NewInstance();
                // my work number in milliseconds:
                Duration myPhone = df.NewDuration(9054133519L);
                Duration myLife = df.NewDuration(true, 29, 2, 15, 13, 45, 0);
                int compareVal = myPhone.Compare(myLife);
                switch (compareVal) {
                    case DatatypeConstants.LESSER:
                        Console.Out.WriteLine("There are fewer milliseconds in my phone number than my lifespan.");
                        break;
                    case DatatypeConstants.EQUAL:
                        Console.Out.WriteLine("The same number of milliseconds are in my phone number and my lifespan.");
                        break;
                    case DatatypeConstants.GREATER:
                        Console.Out.WriteLine("There are more milliseconds in my phone number than my lifespan.");
                        break;
                    case DatatypeConstants.INDETERMINATE:
                        Console.Out.WriteLine("The comparison could not be carried out.");
                        break; // PORT: Java falls out of the switch
                }

                // create a yearMonthDuration
                Duration ymDuration = df.NewDurationYearMonth("P12Y10M");
                Console.Out.WriteLine("P12Y10M is of type: " + ymDuration.XMLSchemaType);

                // create a dayTimeDuration (really this time)
                Duration dtDuration = df.NewDurationDayTime("P10DT10H12M0S");
                Console.Out.WriteLine("P10DT10H12M0S is of type: " + dtDuration.XMLSchemaType);

                // try to fool the factory!
                try {
                    ymDuration = df.NewDurationYearMonth("P12Y10M1D");
                }
                catch (ArgumentException) {
                    Console.Out.WriteLine("'duration': P12Y10M1D is not 'yearMonthDuration'!!!");
                }

                XMLGregorianCalendar xgc = df.NewXMLGregorianCalendar();
                xgc.Year = 1975;
                xgc.Month = DatatypeConstants.AUGUST;
                xgc.Day = 11;
                xgc.Hour = 6;
                xgc.Minute = 44;
                xgc.Second = 0;
                xgc.Millisecond = 0;
                xgc.Timezone = 5;
                xgc.Add(myPhone);
                Console.Out.WriteLine("The approximate end of the number of milliseconds in my phone number was " + xgc);

                //adding a duration to XMLGregorianCalendar
                xgc.Add(myLife);
                Console.Out.WriteLine("Adding the duration myLife to the above calendar:" + xgc);

                // create a new XMLGregorianCalendar using the string format of xgc.
                XMLGregorianCalendar xgcCopy = df.NewXMLGregorianCalendar(xgc.ToXMLFormat());

                // should be equal-if not what happened!!
                if (xgcCopy.Compare(xgc) != DatatypeConstants.EQUAL) {
                    Console.Out.WriteLine("oooops!");
                }
                else {
                    Console.Out.WriteLine("Very good: " + xgc +  " is equal to " + xgcCopy);
                }
            }
            catch (DatatypeConfigurationException dce) {
                Console.Error.WriteLine("error: Datatype error occurred - " + dce.Message);
                dce.PrintStackTrace(Console.Error);
            }
        }

        // main(String[])
    }
}

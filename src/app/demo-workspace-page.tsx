import { cookies } from 'next/headers';
import { redirect } from 'next/navigation';
import { demoHome, demoSessionCookie, verifyDemoSession, type DemoRole } from '@/lib/demo-session';
import { DemoWorkspace } from './hub-demo';

// Segunda checagem da regra no servidor, além do middleware.
export async function DemoWorkspacePage({ role }: { role: DemoRole }) {
  const session = await verifyDemoSession((await cookies()).get(demoSessionCookie)?.value);
  if (!session) redirect('/login');
  if (session.role !== role) redirect(demoHome[session.role]);
  return <DemoWorkspace viewer={{ name: session.name, area: role === 'admin' ? 'management' : 'client' }} />;
}
